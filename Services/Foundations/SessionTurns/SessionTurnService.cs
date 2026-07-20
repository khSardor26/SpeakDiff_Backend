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
using SpeakDiff.Api.Models.Foundations.SessionTurns;

namespace SpeakDiff.Api.Services.Foundations.SessionTurns
{
    public partial class SessionTurnService : ISessionTurnService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SessionTurnService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SessionTurn> AddSessionTurnAsync(SessionTurn sessionTurn) =>
        TryCatch(async () =>
        {
            ValidateSessionTurnOnAdd(sessionTurn);
            return await this.storageBroker.InsertSessionTurnAsync(sessionTurn);
        });

        public IQueryable<SessionTurn> RetrieveAllSessionTurns() =>
        TryCatch(() => this.storageBroker.SelectAllSessionTurns());

        public ValueTask<SessionTurn> RetrieveSessionTurnByIdAsync(Guid sessionTurnId) =>
        TryCatch(async () =>
        {
            ValidateSessionTurnId(sessionTurnId);

            SessionTurn maybeSessionTurn =
                await this.storageBroker.SelectSessionTurnByIdAsync(sessionTurnId);

            ValidateStorageSessionTurn(maybeSessionTurn, sessionTurnId);
            return maybeSessionTurn;
        });

        public ValueTask<SessionTurn> ModifySessionTurnAsync(SessionTurn sessionTurn) =>
        TryCatch(async () =>
        {
            ValidateSessionTurnOnModify(sessionTurn);

            SessionTurn maybeSessionTurn =
                await this.storageBroker.SelectSessionTurnByIdAsync(sessionTurn.Id);

            ValidateStorageSessionTurn(maybeSessionTurn, sessionTurn.Id);
            return await this.storageBroker.UpdateSessionTurnAsync(sessionTurn);
        });

        public ValueTask<SessionTurn> RemoveSessionTurnByIdAsync(Guid sessionTurnId) =>
        TryCatch(async () =>
        {
            ValidateSessionTurnId(sessionTurnId);

            SessionTurn maybeSessionTurn =
                await this.storageBroker.SelectSessionTurnByIdAsync(sessionTurnId);

            ValidateStorageSessionTurn(maybeSessionTurn, sessionTurnId);
            return await this.storageBroker.DeleteSessionTurnAsync(maybeSessionTurn);
        });
    }
}
