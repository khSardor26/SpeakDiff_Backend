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
using SpeakDiff.Api.Models.Foundations.Positions;

namespace SpeakDiff.Api.Services.Foundations.Positions
{
    public partial class PositionService : IPositionService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public PositionService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Position> AddPositionAsync(Position position) =>
        TryCatch(async () =>
        {
            ValidatePositionOnAdd(position);

            DateTimeOffset now = this.dateTimeBroker.GetCurrentDateTimeOffset();
            position.CreatedDate = now;
            position.UpdatedDate = now;

            return await this.storageBroker.InsertPositionAsync(position);
        });

        public IQueryable<Position> RetrieveAllPositions() =>
        TryCatch(() => this.storageBroker.SelectAllPositions());

        public ValueTask<Position> RetrievePositionByIdAsync(Guid positionId) =>
        TryCatch(async () =>
        {
            ValidatePositionId(positionId);

            Position maybePosition =
                await this.storageBroker.SelectPositionByIdAsync(positionId);

            ValidateStoragePosition(maybePosition, positionId);

            return maybePosition;
        });

        public ValueTask<Position> ModifyPositionAsync(Position position) =>
        TryCatch(async () =>
        {
            ValidatePositionOnModify(position);

            Position maybePosition =
                await this.storageBroker.SelectPositionByIdAsync(position.Id);

            ValidateStoragePosition(maybePosition, position.Id);

            position.CreatedDate = maybePosition.CreatedDate;
            position.UpdatedDate = this.dateTimeBroker.GetCurrentDateTimeOffset();

            return await this.storageBroker.UpdatePositionAsync(position);
        });

        public ValueTask<Position> RemovePositionByIdAsync(Guid positionId) =>
        TryCatch(async () =>
        {
            ValidatePositionId(positionId);

            Position maybePosition =
                await this.storageBroker.SelectPositionByIdAsync(positionId);

            ValidateStoragePosition(maybePosition, positionId);

            return await this.storageBroker.DeletePositionAsync(maybePosition);
        });
    }
}
