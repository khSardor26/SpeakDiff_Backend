// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.MockSessions;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<MockSession> InsertMockSessionAsync(MockSession mockSession);
        IQueryable<MockSession> SelectAllMockSessions();
        ValueTask<MockSession> SelectMockSessionByIdAsync(Guid mockSessionId);

        // Eager-loads the full transcript: every SessionTurn (ordered by
        // SortOrder) plus its FeedbackInsight, if analysis has finished.
        // SelectMockSessionByIdAsync above uses FindAsync, which does NOT
        // load navigation properties — so it can never return the turns.
        // This is a separate method because it's a different EF code path
        // (.Include/.ThenInclude), not something FindAsync can do.
        ValueTask<MockSession> SelectMockSessionWithTurnsByIdAsync(Guid mockSessionId);

        ValueTask<MockSession> UpdateMockSessionAsync(MockSession mockSession);
        ValueTask<MockSession> DeleteMockSessionAsync(MockSession mockSession);
    }
}
