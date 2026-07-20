// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.MockSessions;
using Microsoft.EntityFrameworkCore;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<MockSession> MockSessions { get; set; }

        public async ValueTask<MockSession> InsertMockSessionAsync(MockSession mockSession) =>
            await InsertAsync(mockSession);

        public IQueryable<MockSession> SelectAllMockSessions() =>
            SelectAll<MockSession>().AsNoTracking();

        public async ValueTask<MockSession> SelectMockSessionByIdAsync(Guid mockSessionId) =>
            await SelectAsync<MockSession>(mockSessionId);

        public async ValueTask<MockSession> SelectMockSessionWithTurnsByIdAsync(Guid mockSessionId) =>
            await SelectAll<MockSession>()
                .AsNoTracking()
                .Include(session => session.Turns.OrderBy(turn => turn.SortOrder))
                    .ThenInclude(turn => turn.FeedbackInsight)
                .FirstOrDefaultAsync(session => session.Id == mockSessionId);

        public async ValueTask<MockSession> UpdateMockSessionAsync(MockSession mockSession) =>
            await UpdateAsync(mockSession);

        public async ValueTask<MockSession> DeleteMockSessionAsync(MockSession mockSession) =>
            await DeleteAsync(mockSession);
    }
}
