// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Users;

namespace SpeakDiff.Api.Services.Foundations.Users
{
    public interface IUserService
    {
        IQueryable<ApplicationUser> RetrieveAllUsers();
        ValueTask<ApplicationUser> RetrieveUserByIdAsync(Guid userId);
        ValueTask<ApplicationUser> ModifyUserAsync(ApplicationUser user);
        ValueTask<ApplicationUser> RemoveUserByIdAsync(Guid userId);
    }
}
