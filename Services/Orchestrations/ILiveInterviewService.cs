// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace SpeakDiff.Api.Services.Orchestrations
{
    // Orchestration service: owns the live interview business flow.
    //  - pumps audio between the user's browser socket and the Gemini broker
    //  - builds each conversation "turn" from transcription text
    //  - saves finished turns to the database
    //  - queues each turn for background AI analysis
    public interface ILiveInterviewService
    {
        Task RelaySessionAsync(
            WebSocket userWebSocket,
            string systemInstruction,
            Guid mockSessionId,
            CancellationToken cancellationToken);
    }
}
