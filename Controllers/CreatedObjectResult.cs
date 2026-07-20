// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SpeakDiff.Api.Controllers
{
    public class CreatedObjectResult : ObjectResult
    {
        public CreatedObjectResult(object value)
            : base(value)
        {
            this.StatusCode = StatusCodes.Status201Created;
        }
    }
}
