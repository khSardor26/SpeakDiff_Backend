// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.Positions;
using SpeakDiff.Api.Services.Foundations.Positions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace SpeakDiff.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PositionsController : ControllerBase
    {
        private readonly IPositionService positionService;

        public PositionsController(IPositionService positionService) =>
            this.positionService = positionService;

        [HttpPost]
        public async ValueTask<ActionResult<Position>> PostPositionAsync(Position position)
        {
            Position addedPosition = await this.positionService.AddPositionAsync(position);
            return new CreatedObjectResult(addedPosition);
        }

        [HttpGet]
        [EnableQuery]
        public ActionResult<IQueryable<Position>> GetAllPositions() =>
            Ok(this.positionService.RetrieveAllPositions());

        [HttpGet("{positionId}")]
        public async ValueTask<ActionResult<Position>> GetPositionByIdAsync(Guid positionId)
        {
            Position position = await this.positionService.RetrievePositionByIdAsync(positionId);
            return Ok(position);
        }

        [HttpPut]
        public async ValueTask<ActionResult<Position>> PutPositionAsync(Position position)
        {
            Position modifiedPosition = await this.positionService.ModifyPositionAsync(position);
            return Ok(modifiedPosition);
        }

        [HttpDelete("{positionId}")]
        public async ValueTask<ActionResult<Position>> DeletePositionByIdAsync(Guid positionId)
        {
            Position deletedPosition = await this.positionService.RemovePositionByIdAsync(positionId);
            return Ok(deletedPosition);
        }
    }
}
