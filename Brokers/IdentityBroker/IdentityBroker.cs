// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;

namespace SpeakDiff.Api.Brokers.IdentityBroker
{
    public class IdentityBroker : IIdentityBroker
    {
        private readonly IConfiguration configuration;

        public IdentityBroker(IConfiguration configuration) =>
            this.configuration = configuration;

        public async ValueTask<GoogleJsonWebSignature.Payload> ValidateGoogleTokenAsync(string token)
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { this.configuration["Authentication:Google:ClientId"] }
            };

            return await GoogleJsonWebSignature.ValidateAsync(token, settings);
        }
    }
}
