// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        // Users DbSet is inherited from IdentityDbContext<ApplicationUser, ...>

        public IQueryable<ApplicationUser> SelectAllUsers() =>
            SelectAll<ApplicationUser>().AsNoTracking();

        public async ValueTask<ApplicationUser> SelectUserByIdAsync(Guid userId) =>
            await SelectAsync<ApplicationUser>(userId);

        public async ValueTask<ApplicationUser> UpdateUserAsync(ApplicationUser user) =>
            await UpdateAsync(user);

        public async ValueTask<ApplicationUser> DeleteUserAsync(ApplicationUser user) =>
            await DeleteAsync(user);
    }
}
