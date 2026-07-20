// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.MockSessions;
using SpeakDiff.Api.Services.Foundations.MockSessions;
using SpeakDiff.Api.Services.Orchestrations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace SpeakDiff.Api.Controllers
{
    [ApiController]
    [Route("api/session")]
    public class SessionController : ControllerBase
    {
        private const string DefaultInterviewerPrompt =
            "You are a strict but fair senior software-engineering interviewer running a " +
            "behavioral interview. Ask exactly ONE question at a time and wait for the " +
            "candidate's spoken answer before continuing. Probe with follow-ups when answers " +
            "are vague, keep your turns short and conversational, and never answer on the " +
            "candidate's behalf. Continuously evaluate communication, ownership, and " +
            "problem-solving, and adapt difficulty to the candidate's responses, maximum 5 questions then finish the interview.";

        private readonly ILiveInterviewService liveInterviewService;
        private readonly IMockSessionService mockSessionService;
        private readonly ILogger<SessionController> logger;

        public SessionController(
            ILiveInterviewService liveInterviewService,
            IMockSessionService mockSessionService,
            ILogger<SessionController> logger)
        {
            this.liveInterviewService = liveInterviewService;
            this.mockSessionService = mockSessionService;
            this.logger = logger;
        }

        [HttpGet("live")]
        public async Task LiveAsync()
        {
            if (!HttpContext.WebSockets.IsWebSocketRequest)
            {
                HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            // ── 1. Auth guardrail ─────────────────────────────────────────────────
            if (!Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out Guid userId))
            {
                HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            // ── 2. Create the MockSession record ──────────────────────────────────
            string role = HttpContext.Request.Query["role"];
            string company = HttpContext.Request.Query["company"];

            DateTimeOffset now = DateTimeOffset.UtcNow;

            var mockSession = new MockSession
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Company = Guid.TryParse(company, out Guid companyId)
                    ? companyId
                    : Guid.Empty,
                Title = string.IsNullOrWhiteSpace(role)
                    ? "Behavioral Interview"
                    : role,
                DurationInMinutes = 30,
                CreatedDate = now,
                UpdatedDate = now
            };

            await this.mockSessionService.AddMockSessionAsync(mockSession);

            this.logger.LogInformation(
                "[SESSION STARTED] MockSession {SessionId} created for user {UserId}.",
                mockSession.Id, userId);

            // ── 3. Accept WebSocket and hand off to the live interview service ─────
            using WebSocket userWebSocket =
                await HttpContext.WebSockets.AcceptWebSocketAsync();

            string systemInstruction = BuildSystemInstruction(role);

            await this.liveInterviewService.RelaySessionAsync(
                userWebSocket,
                systemInstruction,
                mockSession.Id,
                HttpContext.RequestAborted);
        }

        private static string BuildSystemInstruction(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                return DefaultInterviewerPrompt;
            }

            return $"{DefaultInterviewerPrompt}\n\nTarget role / context: {role}.";
        }
    }
}
