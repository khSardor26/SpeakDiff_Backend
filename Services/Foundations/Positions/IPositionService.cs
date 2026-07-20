// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.Positions;

namespace SpeakDiff.Api.Services.Foundations.Positions
{
    public interface IPositionService
    {
        ValueTask<Position> AddPositionAsync(Position position);
        IQueryable<Position> RetrieveAllPositions();
        ValueTask<Position> RetrievePositionByIdAsync(Guid positionId);
        ValueTask<Position> ModifyPositionAsync(Position position);
        ValueTask<Position> RemovePositionByIdAsync(Guid positionId);
    }
}
