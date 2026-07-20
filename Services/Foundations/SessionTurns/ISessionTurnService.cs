// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.SessionTurns;

namespace SpeakDiff.Api.Services.Foundations.SessionTurns
{
    public interface ISessionTurnService
    {
        ValueTask<SessionTurn> AddSessionTurnAsync(SessionTurn sessionTurn);
        IQueryable<SessionTurn> RetrieveAllSessionTurns();
        ValueTask<SessionTurn> RetrieveSessionTurnByIdAsync(Guid sessionTurnId);
        ValueTask<SessionTurn> ModifySessionTurnAsync(SessionTurn sessionTurn);
        ValueTask<SessionTurn> RemoveSessionTurnByIdAsync(Guid sessionTurnId);
    }
}
