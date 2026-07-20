// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Brokers.IdentityBroker;
using SpeakDiff.Api.Brokers.Storages;
using SpeakDiff.Api.Models.Users;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;

namespace SpeakDiff.Api.Services.Orchestrations
{
    public class GoogleAuthService : IGoogleAuthService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IIdentityBroker identityBroker;
        private readonly UserManager<ApplicationUser> userManager;

        public GoogleAuthService(
            IStorageBroker storageBroker,
            IIdentityBroker identityBroker,
            UserManager<ApplicationUser> userManager)
        {
            this.storageBroker = storageBroker;
            this.identityBroker = identityBroker;
            this.userManager = userManager;
        }

        public async Task<ApplicationUser> AuthenticateGoogleUserAsync(string googleToken)
        {
            GoogleJsonWebSignature.Payload payload =
                await this.identityBroker.ValidateGoogleTokenAsync(googleToken);

            ApplicationUser maybeUser =
                await this.storageBroker.SelectUserByEmailAsync(payload.Email);

            if (maybeUser is null)
            {
                ApplicationUser newUser = CreateNewUserWithGoogleEmail(payload);

                // IMPORTANT: use UserManager.CreateAsync, not a raw storageBroker
                // insert. Identity requires SecurityStamp/ConcurrencyStamp/
                // NormalizedUserName/NormalizedEmail to be set on every user
                // (sign-in fails with "User security stamp cannot be null"
                // otherwise). UserManager is Identity's own broker for user
                // creation and sets all of those correctly; a hand-built
                // insert does not.
                IdentityResult result = await this.userManager.CreateAsync(newUser);

                if (!result.Succeeded)
                {
                    string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create Google user: {errors}");
                }

                return newUser;
            }

            // Defensive self-heal: a user created before this fix existed (or
            // any other row that slipped in without going through UserManager)
            // can be missing SecurityStamp, which makes SignInManager throw
            // later with a much less obvious error. Regenerate it here so
            // sign-in never breaks on stale/bad data.
            if (string.IsNullOrEmpty(maybeUser.SecurityStamp))
            {
                await this.userManager.UpdateSecurityStampAsync(maybeUser);
            }

            return maybeUser;
        }

        private static ApplicationUser CreateNewUserWithGoogleEmail(
            GoogleJsonWebSignature.Payload payload) =>
            new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = payload.Email,
                Email = payload.Email,
                EmailConfirmed = true,
                FirstName = payload.GivenName,
                LastName = payload.FamilyName,
                CreatedDate = DateTimeOffset.UtcNow,
                UpdatedDate = DateTimeOffset.UtcNow
            };
    }
}
