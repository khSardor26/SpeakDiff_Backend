// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.SessionTurns;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<SessionTurn> InsertSessionTurnAsync(SessionTurn sessionTurn);
        IQueryable<SessionTurn> SelectAllSessionTurns();
        ValueTask<SessionTurn> SelectSessionTurnByIdAsync(Guid sessionTurnId);
        ValueTask<SessionTurn> UpdateSessionTurnAsync(SessionTurn sessionTurn);
        ValueTask<SessionTurn> DeleteSessionTurnAsync(SessionTurn sessionTurn);
    }
}
