// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace SpeakDiff.Api.Brokers.Gemini
{
    // Registered as TRANSIENT: each interview session gets its own broker
    // instance because each holds its own live socket (ClientWebSocket).
    public sealed class GeminiBroker : IGeminiBroker, IDisposable
    {
        private const string GeminiWssUrlFormat =
            "wss://generativelanguage.googleapis.com/ws/" +
            "google.ai.generativelanguage.v1beta.GenerativeService.BidiGenerateContent?key={0}";

        // Confirmed to exist in Google's model catalog as "Gemini 3.1 Flash
        // Live Preview" (id: gemini-3.1-flash-live-preview). If your API key
        // isn't allowlisted for it, ConfirmSetupAsync below will surface that
        // as a clear exception with Gemini's exact rejection reason instead of
        // failing silently (which is what produced zero SessionTurns before).
        private const string Model = "models/gemini-3.1-flash-live-preview";
        private const string VoiceName = "Aoede";
        private const int ReceiveBufferSize = 32 * 1024;

        private readonly string apiKey;
        private readonly ClientWebSocket socket;

        public GeminiBroker(IConfiguration configuration)
        {
            this.apiKey = configuration["GEMINI_API_KEY"];
            this.socket = new ClientWebSocket();
        }

        public WebSocketState State => this.socket.State;

        public async Task ConnectAsync(
            string systemInstruction,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(this.apiKey))
            {
                throw new InvalidOperationException(
                    "GEMINI_API_KEY is not configured.");
            }

            var uri = new Uri(string.Format(GeminiWssUrlFormat, this.apiKey));

            try
            {
                await this.socket.ConnectAsync(uri, cancellationToken);
                await SendSetupAsync(systemInstruction, cancellationToken);
            }
            catch (Exception exception)
            {
                // Wrap with the model name so a rejected/gated model (e.g. a
                // preview model your API key isn't allowlisted for) is obvious
                // in the logs instead of showing up as a bare WebSocketException.
                throw new InvalidOperationException(
                    $"Failed to connect/setup Gemini Live using model '{Model}'. " +
                    "If this model is a preview model, your API key may not be " +
                    "allowlisted for its live-streaming endpoint yet. " +
                    $"Inner error: {exception.Message}",
                    exception);
            }
        }

        // The very first message Gemini sends back after "setup" should be
        // "setupComplete". If the model is rejected/gated, Gemini often closes
        // the socket (or sends an error) at this point instead — before any
        // audio or transcription ever flows. Call this right after ConnectAsync
        // so a bad model shows up immediately instead of silently producing
        // zero SessionTurns for the whole interview.
        public async Task<GeminiMessage> ConfirmSetupAsync(CancellationToken cancellationToken)
        {
            GeminiMessage first = await ReceiveAsync(cancellationToken);

            if (first.IsClose)
            {
                throw new InvalidOperationException(
                    $"Gemini closed the connection immediately after setup " +
                    $"(model '{Model}'). Status={first.CloseStatus} " +
                    $"Description={first.CloseStatusDescription}. " +
                    "This usually means the model is not accessible with your " +
                    "current API key (e.g. a gated preview model).");
            }

            return first;
        }

        public async Task SendUserMessageAsync(
            byte[] userMessage,
            CancellationToken cancellationToken)
        {
            byte[] outbound = TransformUserRealtimeInput(userMessage);

            await this.socket.SendAsync(
                new ArraySegment<byte>(outbound),
                WebSocketMessageType.Text,
                endOfMessage: true,
                cancellationToken);
        }

        public async Task<GeminiMessage> ReceiveAsync(CancellationToken cancellationToken)
        {
            var buffer = new byte[ReceiveBufferSize];
            using var messageStream = new MemoryStream();
            WebSocketReceiveResult result;

            // Keep reading network frames until this logical message is complete.
            do
            {
                result = await this.socket.ReceiveAsync(
                    new ArraySegment<byte>(buffer), cancellationToken);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    return new GeminiMessage
                    {
                        IsClose = true,
                        CloseStatus = this.socket.CloseStatus,
                        CloseStatusDescription = this.socket.CloseStatusDescription
                    };
                }

                messageStream.Write(buffer, 0, result.Count);
            }
            while (!result.EndOfMessage);

            return new GeminiMessage
            {
                Data = messageStream.ToArray(),
                MessageType = result.MessageType
            };
        }

        public async Task CloseAsync(CancellationToken cancellationToken)
        {
            if (this.socket.State == WebSocketState.Open
                || this.socket.State == WebSocketState.CloseReceived)
            {
                await this.socket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure,
                    "Session ended",
                    cancellationToken);
            }
        }

        public void Dispose() => this.socket.Dispose();

        // ── Gemini wire-protocol details (this is why the broker exists) ──────────

        // Gemini requires a one-time JSON "setup" frame before any audio.
        private async Task SendSetupAsync(
            string systemInstruction,
            CancellationToken cancellationToken)
        {
            var setupMessage = new
            {
                setup = new
                {
                    model = Model,
                    generationConfig = new
                    {
                        responseModalities = new[] { "AUDIO" },
                        speechConfig = new
                        {
                            voiceConfig = new
                            {
                                prebuiltVoiceConfig = new { voiceName = VoiceName }
                            }
                        }
                    },
                    // Without these two, Gemini never sends "inputTranscription" /
                    // "outputTranscription" text frames — only raw audio. Our turn
                    // state machine (LiveInterviewService) reads those transcription
                    // frames to build each SessionTurn, so without this config no
                    // turn is ever saved. Empty objects are enough to turn it on.
                    inputAudioTranscription = new { },
                    outputAudioTranscription = new { },
                    systemInstruction = new
                    {
                        parts = new[] { new { text = systemInstruction } }
                    }
                }
            };

            // Gemini is strict about camelCase field names.
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            byte[] payload = Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(setupMessage, options));

            await this.socket.SendAsync(
                new ArraySegment<byte>(payload),
                WebSocketMessageType.Text,
                endOfMessage: true,
                cancellationToken);
        }

        // The browser still sends the deprecated "mediaChunks" shape.
        // Gemini now wants "realtimeInput.audio". We adapt it here because
        // matching an external API's wire format is a broker (transport) concern,
        // NOT business logic.
        private static byte[] TransformUserRealtimeInput(byte[] message)
        {
            try
            {
                using var document = JsonDocument.Parse(message);
                JsonElement root = document.RootElement;

                if (root.ValueKind != JsonValueKind.Object
                    || !root.TryGetProperty("realtimeInput", out JsonElement realtimeInput)
                    || !realtimeInput.TryGetProperty("mediaChunks", out JsonElement mediaChunks)
                    || mediaChunks.ValueKind != JsonValueKind.Array)
                {
                    return message;
                }

                string mimeType = null;
                using var pcm = new MemoryStream();

                foreach (JsonElement chunk in mediaChunks.EnumerateArray())
                {
                    if (mimeType is null
                        && chunk.TryGetProperty("mimeType", out JsonElement mimeElement))
                    {
                        mimeType = mimeElement.GetString();
                    }

                    if (chunk.TryGetProperty("data", out JsonElement dataElement))
                    {
                        string base64 = dataElement.GetString();

                        if (!string.IsNullOrEmpty(base64))
                            pcm.Write(Convert.FromBase64String(base64));
                    }
                }

                mimeType ??= "audio/pcm;rate=16000";

                string field = mimeType.StartsWith("video", StringComparison.OrdinalIgnoreCase)
                    ? "video"
                    : "audio";

                var rewritten = new
                {
                    realtimeInput = new Dictionary<string, object>
                    {
                        [field] = new
                        {
                            mimeType,
                            data = Convert.ToBase64String(pcm.ToArray())
                        }
                    }
                };

                return JsonSerializer.SerializeToUtf8Bytes(rewritten);
            }
            catch (JsonException)
            {
                // Not JSON we recognise — forward the original bytes untouched.
                return message;
            }
        }
    }
}
