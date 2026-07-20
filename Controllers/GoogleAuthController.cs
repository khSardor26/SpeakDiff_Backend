// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Users;
using SpeakDiff.Api.Services.Orchestrations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace SpeakDiff.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class GoogleAuthController : ControllerBase
    {
        private readonly IGoogleAuthService googleAuthService;
        private readonly SignInManager<ApplicationUser> signInManager;

        public GoogleAuthController(
            IGoogleAuthService googleAuthService,
            SignInManager<ApplicationUser> signInManager)
        {
            this.googleAuthService = googleAuthService;
            this.signInManager = signInManager;
        }

        // This IS the login mechanism, so it must stay reachable without a
        // token yet — the global [Authorize] filter in Program.cs would
        // otherwise block a first-time sign-in before it could ever produce
        // one.
        [AllowAnonymous]
        [HttpPost("google")]
        public async Task<IActionResult> GoogleSignIn([FromBody] Dictionary<string, string> data)
        {
            ApplicationUser user =
                await this.googleAuthService.AuthenticateGoogleUserAsync(data["token"]);

            var principal = await this.signInManager.CreateUserPrincipalAsync(user);
            await HttpContext.SignInAsync(IdentityConstants.BearerScheme, principal);

            return Empty;
        }
    }
}