// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Threading.Tasks;
using SpeakDiff.Api.Models.Users;

namespace SpeakDiff.Api.Services.Orchestrations
{
    // Orchestration service: signing a user in with Google touches THREE
    // things at once (the Google token broker, the storage broker, and
    // Identity's UserManager), so it does not fit the single-entity
    // Foundation pattern used by CompanyService/PositionService/etc. That is
    // why it lives here alongside the other multi-step flows.
    public interface IGoogleAuthService
    {
        Task<ApplicationUser> AuthenticateGoogleUserAsync(string googleToken);
    }
}
