// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SpeakDiff.Api.Brokers.Gemini;
using SpeakDiff.Api.Brokers.Loggings;
using SpeakDiff.Api.Brokers.Storages;
using SpeakDiff.Api.Models.Foundations.MockSessions;
using SpeakDiff.Api.Models.Foundations.SessionTurns;

namespace SpeakDiff.Api.Services.Orchestrations
{
    // Registered as SCOPED. The whole interview runs inside one HTTP (WebSocket)
    // request, so a scoped service lives for the entire session. That is why we
    // can inject the scoped IStorageBroker directly and DON'T need the
    // IServiceScopeFactory dance the old broker used.
    public sealed class LiveInterviewService : ILiveInterviewService
    {
        private const int UserBufferSize = 16 * 1024;

        private readonly IGeminiBroker geminiBroker;
        private readonly IStorageBroker storageBroker;
        private readonly SessionAnalysisQueue analysisQueue;
        private readonly ILoggingBroker loggingBroker;

        public LiveInterviewService(
            IGeminiBroker geminiBroker,
            IStorageBroker storageBroker,
            SessionAnalysisQueue analysisQueue,
            ILoggingBroker loggingBroker)
        {
            this.geminiBroker = geminiBroker;
            this.storageBroker = storageBroker;
            this.analysisQueue = analysisQueue;
            this.loggingBroker = loggingBroker;
        }

        public async Task RelaySessionAsync(
            WebSocket userWebSocket,
            string systemInstruction,
            Guid mockSessionId,
            CancellationToken cancellationToken)
        {
            // One shared cancellation source. If EITHER side (user or Gemini)
            // stops, we cancel this token so the OTHER pump also stops promptly.
            using var linkedCts =
                CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            // In-memory state for the turn currently being spoken.
            var interviewer = new StringBuilder();
            var user = new StringBuilder();
            var turn = new TurnState { Sequence = 1 };

            try
            {
                await this.geminiBroker.ConnectAsync(systemInstruction, linkedCts.Token);

                // Fail loudly here if Gemini rejects the model/setup, instead of
                // silently producing zero turns for the whole interview.
                GeminiMessage setupReply =
                    await this.geminiBroker.ConfirmSetupAsync(linkedCts.Token);

                this.loggingBroker.LogInformation(
                    $"[SESSION STARTED] Session={mockSessionId} " +
                    $"SetupReply=\"{Encoding.UTF8.GetString(setupReply.Data)}\"");

                // Two independent loops run at the same time:
                //   - user  -> gemini  (candidate's microphone audio)
                //   - gemini -> user   (interviewer's audio + transcripts)
                Task userToGemini = PumpUserToGeminiAsync(userWebSocket, linkedCts);
                Task geminiToUser = PumpGeminiToUserAsync(
                    userWebSocket, interviewer, user, mockSessionId, turn, linkedCts);

                // Wait for the first loop to end, cancel the sibling, then let
                // both finish cleanly before we tear anything down.
                await Task.WhenAny(userToGemini, geminiToUser);
                await linkedCts.CancelAsync();
                await Task.WhenAll(userToGemini, geminiToUser);
            }
            catch (Exception exception)
            {
                this.loggingBroker.LogError(exception);
            }
            finally
            {
                await linkedCts.CancelAsync();

                // Graceful disconnect: don't lose a half-spoken turn.
                if (interviewer.Length > 0 || user.Length > 0)
                {
                    await SaveTurnAsync(
                        mockSessionId,
                        interviewer.ToString().Trim(),
                        user.ToString().Trim(),
                        turn.Sequence);
                }

                await CloseUserSocketAsync(userWebSocket);
                await this.geminiBroker.CloseAsync(CancellationToken.None);

                this.loggingBroker.LogInformation(
                    $"[SESSION CLOSED] Session={mockSessionId}");
            }
        }

        // ── user -> gemini ────────────────────────────────────────────────────
        // Reads the candidate's audio messages and forwards them to the broker.
        private async Task PumpUserToGeminiAsync(
            WebSocket userWebSocket,
            CancellationTokenSource linkedCts)
        {
            CancellationToken token = linkedCts.Token;
            int messageCount = 0;

            try
            {
                while (!token.IsCancellationRequested
                    && userWebSocket.State == WebSocketState.Open)
                {
                    (byte[] data, bool isClose) =
                        await ReceiveUserMessageAsync(userWebSocket, token);

                    if (isClose)
                    {
                        this.loggingBroker.LogInformation(
                            $"[USER->GEMINI] Browser sent close after " +
                            $"{messageCount} message(s).");

                        return;
                    }

                    if (this.geminiBroker.State != WebSocketState.Open)
                    {
                        this.loggingBroker.LogWarning(
                            $"[USER->GEMINI] Gemini socket not open " +
                            $"(state={this.geminiBroker.State}) after " +
                            $"{messageCount} message(s) from browser — stopping.");

                        return;
                    }

                    messageCount++;

                    // Log only the first message so we know audio is actually
                    // arriving from the browser, without flooding the console.
                    if (messageCount == 1)
                    {
                        this.loggingBroker.LogInformation(
                            $"[USER->GEMINI] First message received from browser " +
                            $"({data.Length} bytes).");
                    }

                    await this.geminiBroker.SendUserMessageAsync(data, token);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when the sibling loop ends and cancels us.
            }
            catch (Exception exception)
            {
                this.loggingBroker.LogError(exception);
            }
            finally
            {
                this.loggingBroker.LogInformation(
                    $"[USER->GEMINI] Pump ending. Total messages from browser: " +
                    $"{messageCount}.");

                linkedCts.Cancel();
            }
        }

        // ── gemini -> user ────────────────────────────────────────────────────
        // Forwards Gemini's audio to the browser AND builds the turn transcript.
        private async Task PumpGeminiToUserAsync(
            WebSocket userWebSocket,
            StringBuilder interviewer,
            StringBuilder user,
            Guid mockSessionId,
            TurnState turn,
            CancellationTokenSource linkedCts)
        {
            CancellationToken token = linkedCts.Token;
            int messageCount = 0;
            int textFrameCount = 0;

            try
            {
                while (!token.IsCancellationRequested
                    && this.geminiBroker.State == WebSocketState.Open)
                {
                    GeminiMessage message = await this.geminiBroker.ReceiveAsync(token);

                    if (message.IsClose)
                    {
                        this.loggingBroker.LogWarning(
                            $"[GEMINI->USER] Gemini closed after {messageCount} " +
                            $"message(s) ({textFrameCount} text). " +
                            $"Status={message.CloseStatus} " +
                            $"Description={message.CloseStatusDescription}");

                        return;
                    }

                    messageCount++;

                    if (messageCount == 1)
                    {
                        this.loggingBroker.LogInformation(
                            $"[GEMINI->USER] First message from Gemini " +
                            $"(type={message.MessageType}, {message.Data.Length} bytes).");
                    }

                    // Forward audio to the browser FIRST to keep latency low.
                    if (userWebSocket.State == WebSocketState.Open)
                    {
                        await userWebSocket.SendAsync(
                            new ArraySegment<byte>(message.Data),
                            message.MessageType,
                            endOfMessage: true,
                            token);
                    }

                    // IMPORTANT: do NOT gate this on message.MessageType == Text.
                    // Diagnostics showed Gemini sends its JSON control messages
                    // (transcription, turnComplete, etc.) using the WebSocket
                    // *binary* opcode too, not just raw PCM audio — so every
                    // JSON frame was being silently skipped here before. We now
                    // always attempt to parse; real binary audio bytes simply
                    // fail JSON parsing and are ignored (see the catch below).
                    bool wasJson = await ProcessGeminiFrameAsync(
                        message.Data, interviewer, user, mockSessionId, turn);

                    if (wasJson)
                    {
                        textFrameCount++;

                        if (textFrameCount <= 3)
                        {
                            this.loggingBroker.LogInformation(
                                $"[GEMINI->USER] JSON frame #{textFrameCount} " +
                                $"(wire type={message.MessageType}): " +
                                $"{Encoding.UTF8.GetString(message.Data)}");
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Expected on cancellation.
            }
            catch (Exception exception)
            {
                this.loggingBroker.LogError(exception);
            }
            finally
            {
                this.loggingBroker.LogInformation(
                    $"[GEMINI->USER] Pump ending. Total messages from Gemini: " +
                    $"{messageCount} ({textFrameCount} text frames).");

                linkedCts.Cancel();
            }
        }

        // Turn state machine: Gemini streams transcription text in pieces, then
        // sends "turnComplete: true" when the candidate has finished answering.
        // Returns true if "raw" was valid JSON (i.e. a Gemini control message,
        // as opposed to raw PCM audio bytes) — used only for logging upstream.
        private async Task<bool> ProcessGeminiFrameAsync(
            byte[] raw,
            StringBuilder interviewer,
            StringBuilder user,
            Guid mockSessionId,
            TurnState turn)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(raw);

                if (!document.RootElement.TryGetProperty(
                    "serverContent", out JsonElement serverContent))
                {
                    return true;
                }

                if (serverContent.TryGetProperty("outputTranscription", out JsonElement outT)
                    && outT.TryGetProperty("text", out JsonElement outText))
                {
                    interviewer.Append(outText.GetString());
                }

                if (serverContent.TryGetProperty("inputTranscription", out JsonElement inT)
                    && inT.TryGetProperty("text", out JsonElement inText))
                {
                    user.Append(inText.GetString());
                }

                bool turnComplete =
                    serverContent.TryGetProperty("turnComplete", out JsonElement tc)
                    && tc.GetBoolean();

                if (!turnComplete)
                    return true;

                string question = interviewer.ToString().Trim();
                string answer = user.ToString().Trim();

                if (question.Length > 0 || answer.Length > 0)
                {
                    await SaveTurnAsync(mockSessionId, question, answer, turn.Sequence);

                    interviewer.Clear();
                    user.Clear();
                    turn.Sequence++;
                }

                return true;
            }
            catch (JsonException)
            {
                // Real binary PCM audio bytes — not JSON, nothing to interpret.
                return false;
            }
        }

        // Saves the finished turn, then hands its id to the background queue.
        // Heavy AI work is NOT done here — we only enqueue, so the live loop
        // never blocks waiting on the analysis model.
        private async Task SaveTurnAsync(
            Guid mockSessionId,
            string interviewerQuestion,
            string userResponse,
            int sortOrder)
        {
            var sessionTurn = new SessionTurn
            {
                Id = Guid.NewGuid(),
                MockSessionId = mockSessionId,
                SortOrder = sortOrder,
                InterviewerQuestion = interviewerQuestion,
                UserResponse = userResponse
            };

            await this.storageBroker.InsertSessionTurnAsync(sessionTurn);
            this.analysisQueue.Enqueue(sessionTurn.Id);

            this.loggingBroker.LogInformation(
                $"[TURN COMPLETED] Turn={sortOrder} enqueued Id={sessionTurn.Id}");
        }

        // Reassembles one full message from the browser socket.
        private static async Task<(byte[] Data, bool IsClose)> ReceiveUserMessageAsync(
            WebSocket userWebSocket,
            CancellationToken token)
        {
            var buffer = new byte[UserBufferSize];
            using var messageStream = new MemoryStream();
            WebSocketReceiveResult result;

            do
            {
                result = await userWebSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer), token);

                if (result.MessageType == WebSocketMessageType.Close)
                    return (Array.Empty<byte>(), true);

                messageStream.Write(buffer, 0, result.Count);
            }
            while (!result.EndOfMessage);

            return (messageStream.ToArray(), false);
        }

        private async Task CloseUserSocketAsync(WebSocket userWebSocket)
        {
            try
            {
                if (userWebSocket.State == WebSocketState.Open
                    || userWebSocket.State == WebSocketState.CloseReceived)
                {
                    await userWebSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Session ended",
                        CancellationToken.None);
                }
            }
            catch (Exception exception)
            {
                this.loggingBroker.LogError(exception);
            }
        }

        // A tiny mutable holder: async methods can't take "ref int", so we share
        // the turn counter between the pump loops through an object instead.
        private sealed class TurnState
        {
            public int Sequence { get; set; }
        }
    }
}
