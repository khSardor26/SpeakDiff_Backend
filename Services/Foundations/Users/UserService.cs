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
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Users;

namespace SpeakDiff.Api.Services.Foundations.Users
{
    public partial class UserService : IUserService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public UserService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }
        
        public IQueryable<ApplicationUser> RetrieveAllUsers() =>
        TryCatch(() => this.storageBroker.SelectAllUsers());

        public ValueTask<ApplicationUser> RetrieveUserByIdAsync(Guid userId) =>
        TryCatch(async () =>
        {
            ValidateUserId(userId);

            ApplicationUser maybeUser =
                await this.storageBroker.SelectUserByIdAsync(userId);

            ValidateStorageUser(maybeUser, userId);

            return maybeUser;
        });

        public ValueTask<ApplicationUser> ModifyUserAsync(ApplicationUser user) =>
        TryCatch(async () =>
        {
            ValidateUserOnModify(user);

            ApplicationUser maybeUser =
                await this.storageBroker.SelectUserByIdAsync(user.Id);

            ValidateStorageUser(maybeUser, user.Id);

            // IMPORTANT: we copy only the PROFILE fields onto the entity that
            // was just loaded from storage — we never persist the client's
            // "user" object directly. A profile-update request only carries
            // profile fields (name, gender, location, etc.); it does NOT
            // (and should not have to) carry Identity-owned fields like
            // Email, PasswordHash, SecurityStamp or ConcurrencyStamp. Those
            // come back as null/default on "user" simply because the client
            // never sent them, and persisting "user" as-is would both wipe
            // out those columns AND fail EF's concurrency check (Identity
            // marks ConcurrencyStamp as a concurrency token, so saving a
            // null/stale value there makes every update look like a
            // conflict, which is what previously caused a 500 on every
            // profile edit).
            maybeUser.FirstName = user.FirstName;
            maybeUser.LastName = user.LastName;
            maybeUser.Location = user.Location;

            // Postgres' "timestamp with time zone" column only accepts
            // DateTimeOffset values with a ZERO offset (UTC) — Npgsql throws
            // ArgumentException on anything else. A birthdate from a browser
            // date picker commonly arrives with the caller's local offset
            // (e.g. "+05:00"), so we normalize to UTC here before it ever
            // reaches the database. ToUniversalTime() preserves the same
            // point in time, it just re-expresses it with Offset = 0.
            maybeUser.Birthdate = user.Birthdate?.ToUniversalTime();

            maybeUser.Gender = user.Gender;
            maybeUser.LinkedIn = user.LinkedIn;
            maybeUser.GitHub = user.GitHub;
            maybeUser.UpdatedDate = this.dateTimeBroker.GetCurrentDateTimeOffset();

            return await this.storageBroker.UpdateUserAsync(maybeUser);
        });

        public ValueTask<ApplicationUser> RemoveUserByIdAsync(Guid userId) =>
        TryCatch(async () =>
        {
            ValidateUserId(userId);

            ApplicationUser maybeUser =
                await this.storageBroker.SelectUserByIdAsync(userId);

            ValidateStorageUser(maybeUser, userId);

            return await this.storageBroker.DeleteUserAsync(maybeUser);
        });
    }
}
