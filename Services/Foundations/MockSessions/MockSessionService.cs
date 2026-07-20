// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Brokers.DateTimes;
using SpeakDiff.Api.Brokers.Loggings;
using SpeakDiff.Api.Brokers.Storages;
using SpeakDiff.Api.Models.Foundations.MockSessions;

namespace SpeakDiff.Api.Services.Foundations.MockSessions
{
    public partial class MockSessionService : IMockSessionService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public MockSessionService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<MockSession> AddMockSessionAsync(MockSession mockSession) =>
        TryCatch(async () =>
        {
            ValidateMockSessionOnAdd(mockSession);

            DateTimeOffset now = this.dateTimeBroker.GetCurrentDateTimeOffset();
            mockSession.CreatedDate = now;
            mockSession.UpdatedDate = now;

            return await this.storageBroker.InsertMockSessionAsync(mockSession);
        });

        public IQueryable<MockSession> RetrieveAllMockSessions() =>
        TryCatch(() => this.storageBroker.SelectAllMockSessions());

        public ValueTask<MockSession> RetrieveMockSessionByIdAsync(Guid mockSessionId) =>
        TryCatch(async () =>
        {
            ValidateMockSessionId(mockSessionId);

            MockSession maybeMockSession =
                await this.storageBroker.SelectMockSessionByIdAsync(mockSessionId);

            ValidateStorageMockSession(maybeMockSession, mockSessionId);

            return maybeMockSession;
        });

        // Full transcript: every SessionTurn (ordered) with its
        // FeedbackInsight, for the session-detail / analysis screen.
        public ValueTask<MockSession> RetrieveMockSessionWithTurnsByIdAsync(Guid mockSessionId) =>
        TryCatch(async () =>
        {
            ValidateMockSessionId(mockSessionId);

            MockSession maybeMockSession =
                await this.storageBroker.SelectMockSessionWithTurnsByIdAsync(mockSessionId);

            ValidateStorageMockSession(maybeMockSession, mockSessionId);

            return maybeMockSession;
        });

        public ValueTask<MockSession> ModifyMockSessionAsync(MockSession mockSession) =>
        TryCatch(async () =>
        {
            ValidateMockSessionOnModify(mockSession);

            MockSession maybeMockSession =
                await this.storageBroker.SelectMockSessionByIdAsync(mockSession.Id);

            ValidateStorageMockSession(maybeMockSession, mockSession.Id);

            mockSession.CreatedDate = maybeMockSession.CreatedDate;
            mockSession.UpdatedDate = this.dateTimeBroker.GetCurrentDateTimeOffset();

            return await this.storageBroker.UpdateMockSessionAsync(mockSession);
        });

        public ValueTask<MockSession> RemoveMockSessionByIdAsync(Guid mockSessionId) =>
        TryCatch(async () =>
        {
            ValidateMockSessionId(mockSessionId);

            MockSession maybeMockSession =
                await this.storageBroker.SelectMockSessionByIdAsync(mockSessionId);

            ValidateStorageMockSession(maybeMockSession, mockSessionId);

            return await this.storageBroker.DeleteMockSessionAsync(maybeMockSession);
        });
    }
}
