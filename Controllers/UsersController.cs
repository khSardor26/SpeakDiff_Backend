// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Users;
using SpeakDiff.Api.Services.Foundations.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace SpeakDiff.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService userService;

        public UsersController(IUserService userService) =>
            this.userService = userService;

        [HttpGet]
        [EnableQuery]
        public ActionResult<IQueryable<ApplicationUser>> GetAllUsers() =>
            Ok(this.userService.RetrieveAllUsers());

        [HttpGet("me")]
        public async ValueTask<ActionResult<ApplicationUser>> GetCurrentUserAsync()
        {
            if (!Guid.TryParse(this.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId))
                return Unauthorized();

            ApplicationUser user = await this.userService.RetrieveUserByIdAsync(userId);

            return Ok(user);
        }
 
        [HttpGet("{userId}")]
        public async ValueTask<ActionResult<ApplicationUser>> GetUserByIdAsync(Guid userId) =>
            Ok(await this.userService.RetrieveUserByIdAsync(userId));


        [HttpPut]
        public async ValueTask<ActionResult<ApplicationUser>> PutUserAsync(ApplicationUser user) =>
            Ok(await this.userService.ModifyUserAsync(user));

        [HttpDelete("{userId}")]
        public async ValueTask<ActionResult<ApplicationUser>> DeleteUserByIdAsync(Guid userId) =>
            Ok(await this.userService.RemoveUserByIdAsync(userId));
    }
}
