// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.Positions;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<Position> InsertPositionAsync(Position position);
        IQueryable<Position> SelectAllPositions();
        ValueTask<Position> SelectPositionByIdAsync(Guid positionId);
        ValueTask<Position> UpdatePositionAsync(Position position);
        ValueTask<Position> DeletePositionAsync(Position position);
    }
}
