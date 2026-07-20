// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace SpeakDiff.Api.Brokers.Gemini
{
    // Thin wrapper around ONE external resource: the Gemini realtime WebSocket.
    //
    // The broker only knows how to talk to Gemini's wire protocol
    // (connect, send, receive, close). It knows NOTHING about mock sessions,
    // turns, the database, or the analysis queue — that is business logic and
    // lives in LiveInterviewService instead. This is the core rule of
    // "The Standard": a broker never contains business logic.
    public interface IGeminiBroker
    {
        WebSocketState State { get; }

        // Opens the socket and sends the one-time "setup" message
        // (model, voice, system instruction) that Gemini requires first.
        Task ConnectAsync(string systemInstruction, CancellationToken cancellationToken);

        // Waits for Gemini's first reply after setup and throws a clear,
        // diagnosable error if Gemini rejected the connection right away
        // (e.g. a gated/inaccessible model) instead of failing silently.
        Task<GeminiMessage> ConfirmSetupAsync(CancellationToken cancellationToken);

        // Sends one user message (raw audio JSON) to Gemini, adapting it to
        // Gemini's expected wire format on the way out.
        Task SendUserMessageAsync(byte[] userMessage, CancellationToken cancellationToken);

        // Waits for and returns the next complete message from Gemini.
        Task<GeminiMessage> ReceiveAsync(CancellationToken cancellationToken);

        Task CloseAsync(CancellationToken cancellationToken);
    }
}
