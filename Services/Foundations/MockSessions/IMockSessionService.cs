// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.MockSessions;

namespace SpeakDiff.Api.Services.Foundations.MockSessions
{
    public interface IMockSessionService
    {
        ValueTask<MockSession> AddMockSessionAsync(MockSession mockSession);
        IQueryable<MockSession> RetrieveAllMockSessions();
        ValueTask<MockSession> RetrieveMockSessionByIdAsync(Guid mockSessionId);
        ValueTask<MockSession> RetrieveMockSessionWithTurnsByIdAsync(Guid mockSessionId);
        ValueTask<MockSession> ModifyMockSessionAsync(MockSession mockSession);
        ValueTask<MockSession> RemoveMockSessionByIdAsync(Guid mockSessionId);
    }
}
