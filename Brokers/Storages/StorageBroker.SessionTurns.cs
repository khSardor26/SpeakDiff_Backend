// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.SessionTurns;
using Microsoft.EntityFrameworkCore;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<SessionTurn> SessionTurns { get; set; }

        public async ValueTask<SessionTurn> InsertSessionTurnAsync(SessionTurn sessionTurn) =>
            await InsertAsync(sessionTurn);

        public IQueryable<SessionTurn> SelectAllSessionTurns() =>
            SelectAll<SessionTurn>().AsNoTracking();

        public async ValueTask<SessionTurn> SelectSessionTurnByIdAsync(Guid sessionTurnId) =>
            await SelectAsync<SessionTurn>(sessionTurnId);

        public async ValueTask<SessionTurn> UpdateSessionTurnAsync(SessionTurn sessionTurn) =>
            await UpdateAsync(sessionTurn);

        public async ValueTask<SessionTurn> DeleteSessionTurnAsync(SessionTurn sessionTurn) =>
            await DeleteAsync(sessionTurn);
    }
}
