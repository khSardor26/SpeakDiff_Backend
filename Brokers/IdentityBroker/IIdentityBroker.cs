// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Google.Apis.Auth;

namespace SpeakDiff.Api.Brokers.IdentityBroker
{
    // Thin wrapper around ONE external resource: Google's token-verification
    // endpoint. It only knows how to validate a Google ID token and hand back
    // the payload — it has no opinion on what happens next (creating a user,
    // signing in, etc.). That decision-making lives in GoogleAuthService.
    public interface IIdentityBroker
    {
        ValueTask<GoogleJsonWebSignature.Payload> ValidateGoogleTokenAsync(string token);
    }
}
