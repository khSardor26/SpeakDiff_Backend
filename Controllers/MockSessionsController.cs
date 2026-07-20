// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.MockSessions;
using SpeakDiff.Api.Services.Foundations.MockSessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace SpeakDiff.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MockSessionsController : ControllerBase
    {
        private readonly IMockSessionService mockSessionService;

        public MockSessionsController(IMockSessionService mockSessionService) =>
            this.mockSessionService = mockSessionService;

        [HttpPost]
        public async ValueTask<ActionResult<MockSession>> PostMockSessionAsync(MockSession mockSession)
        {
            MockSession addedMockSession = await this.mockSessionService.AddMockSessionAsync(mockSession);
            return new CreatedObjectResult(addedMockSession);
        }

        [HttpGet]
        [EnableQuery]
        public ActionResult<IQueryable<MockSession>> GetAllMockSessions() =>
            Ok(this.mockSessionService.RetrieveAllMockSessions());

        [HttpGet("{mockSessionId}")]
        public async ValueTask<ActionResult<MockSession>> GetMockSessionByIdAsync(Guid mockSessionId)
        {
            MockSession mockSession = await this.mockSessionService.RetrieveMockSessionByIdAsync(mockSessionId);
            return Ok(mockSession);
        }

        // GET /api/MockSessions/{mockSessionId}/transcript
        // Returns the session together with every SessionTurn (in speaking
        // order) and each turn's FeedbackInsight if the background analysis
        // worker has finished it yet. This is a SEPARATE route from the plain
        // GetMockSessionByIdAsync above because that one uses EF's
        // FindAsync internally, which never loads navigation properties —
        // Turns always came back empty from it, which is why this route did
        // not exist yet and the frontend got a 404.
        [HttpGet("{mockSessionId}/transcript")]
        public async ValueTask<ActionResult<MockSession>> GetMockSessionTranscriptAsync(Guid mockSessionId)
        {
            MockSession mockSession =
                await this.mockSessionService.RetrieveMockSessionWithTurnsByIdAsync(mockSessionId);

            return Ok(mockSession);
        }

        [HttpPut]
        public async ValueTask<ActionResult<MockSession>> PutMockSessionAsync(MockSession mockSession)
        {
            MockSession modifiedMockSession = await this.mockSessionService.ModifyMockSessionAsync(mockSession);
            return Ok(modifiedMockSession);
        }

        [HttpDelete("{mockSessionId}")]
        public async ValueTask<ActionResult<MockSession>> DeleteMockSessionByIdAsync(Guid mockSessionId)
        {
            MockSession deletedMockSession = await this.mockSessionService.RemoveMockSessionByIdAsync(mockSessionId);
            return Ok(deletedMockSession);
        }
    }
}
