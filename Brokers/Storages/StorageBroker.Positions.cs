// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.Positions;
using Microsoft.EntityFrameworkCore;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<Position> Positions { get; set; }

        public async ValueTask<Position> InsertPositionAsync(Position position) =>
            await InsertAsync(position);

        public IQueryable<Position> SelectAllPositions() =>
            SelectAll<Position>().AsNoTracking();

        public async ValueTask<Position> SelectPositionByIdAsync(Guid positionId) =>
            await SelectAsync<Position>(positionId);

        public async ValueTask<Position> UpdatePositionAsync(Position position) =>
            await UpdateAsync(position);

        public async ValueTask<Position> DeletePositionAsync(Position position) =>
            await DeleteAsync(position);
    }
}
