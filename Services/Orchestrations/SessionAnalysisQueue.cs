// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace SpeakDiff.Api.Services.Orchestrations
{
    /// <summary>
    /// Thread-safe singleton channel that decouples the real-time WebSocket loop
    /// from the background AI analytics worker.
    /// Writers: GeminiLiveBroker (one per active session, concurrent).
    /// Reader:  FeedbackAnalysisWorker (single background consumer).
    /// </summary>
    public sealed class SessionAnalysisQueue
    {
        private readonly Channel<Guid> channel;

        public SessionAnalysisQueue()
        {
            this.channel = Channel.CreateUnbounded<Guid>(
                new UnboundedChannelOptions
                {
                    SingleReader = true,
                    SingleWriter = false,
                    AllowSynchronousContinuations = false
                });
        }

        /// <summary>
        /// Enqueues a completed SessionTurn id for async AI analysis.
        /// Non-blocking; always succeeds on unbounded channel.
        /// </summary>
        public void Enqueue(Guid sessionTurnId) =>
            this.channel.Writer.TryWrite(sessionTurnId);

        /// <summary>
        /// Reads the next SessionTurn id when available.
        /// Awaits until an item is written or the token is cancelled.
        /// </summary>
        public ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken) =>
            this.channel.Reader.ReadAsync(cancellationToken);

        /// <summary>
        /// Returns an async-enumerable stream of all future items.
        /// Used by the background worker's main loop.
        /// </summary>
        public System.Collections.Generic.IAsyncEnumerable<Guid> ReadAllAsync(
            CancellationToken cancellationToken) =>
            this.channel.Reader.ReadAllAsync(cancellationToken);
    }
}
