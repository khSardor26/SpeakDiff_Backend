// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Net.WebSockets;

namespace SpeakDiff.Api.Brokers.Gemini
{
    // A single, fully-reassembled message received from Gemini.
    //
    // NOTE (junior devs): a WebSocket message can arrive split across several
    // network "frames". The broker glues those frames back together and hands
    // the service ONE complete message via this object — so the service never
    // has to worry about frame boundaries.
    public sealed class GeminiMessage
    {
        public byte[] Data { get; init; } = System.Array.Empty<byte>();

        public WebSocketMessageType MessageType { get; init; }

        // True when Gemini closed the connection (no Data in that case).
        public bool IsClose { get; init; }

        public WebSocketCloseStatus? CloseStatus { get; init; }

        public string CloseStatusDescription { get; init; }
    }
}
