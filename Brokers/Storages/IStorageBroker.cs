// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Threading.Tasks;
using SpeakDiff.Api.Models.Users;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<ApplicationUser> SelectUserByEmailAsync(string email);
        ValueTask<T> InsertAsync<T>(T @object) where T : class;
    }
}
