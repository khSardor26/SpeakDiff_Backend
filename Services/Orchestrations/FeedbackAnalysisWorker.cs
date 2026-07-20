// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.FeedbackInsights;
using SpeakDiff.Api.Models.Foundations.MockSessions;
using SpeakDiff.Api.Models.Foundations.SessionTurns;
using SpeakDiff.Api.Brokers.Storages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SpeakDiff.Api.Services.Orchestrations
{
    // Background worker that runs for the whole app lifetime (a singleton).
    //
    // NOTE (junior devs): this worker is a SINGLETON but the database
    // (IStorageBroker) is SCOPED. You cannot inject a scoped service into a
    // singleton directly. So we inject IServiceScopeFactory and open a fresh
    // scope for each queue item (see ProcessTurnAsync). That is the correct,
    // standard way for a long-lived background service to touch the database.
    //
    // This differs from LiveInterviewService, which is itself scoped (it lives
    // for one request) and therefore injects IStorageBroker directly.
    public sealed class FeedbackAnalysisWorker : BackgroundService
    {
        private const string GeminiTextUrlFormat =
            "https://generativelanguage.googleapis.com/v1beta/models/" +
            "gemini-2.5-flash:generateContent?key={0}";

        private const string AnalysisSystemPrompt =
            "Analyze this behavioral interview question and the candidate's answer. " +
            "Assess performance on the target trait based on the STAR method. " +
            "Identify one weak phrase as a 'weakPhraseQuote' and provide a constructive " +
            "'refactoredSuggestion' using strong professional engineering verbs. " +
            "Return response strictly as a single JSON object (no markdown fences) " +
            "matching this structure: " +
            "{ \"traitName\": \"Ownership\", \"score\": 55, " +
            "\"weakPhraseQuote\": \"...\", \"refactoredSuggestion\": \"...\", " +
            "\"generalFeedback\": \"...\" }";

        private readonly SessionAnalysisQueue queue;
        private readonly IServiceScopeFactory scopeFactory;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly ILogger<FeedbackAnalysisWorker> logger;
        private readonly string apiKey;

        public FeedbackAnalysisWorker(
            SessionAnalysisQueue queue,
            IServiceScopeFactory scopeFactory,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<FeedbackAnalysisWorker> logger)
        {
            this.queue = queue;
            this.scopeFactory = scopeFactory;
            this.httpClientFactory = httpClientFactory;
            this.logger = logger;
            this.apiKey = configuration["GEMINI_API_KEY"];
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            this.logger.LogInformation("[ANALYTICS ENGINE] FeedbackAnalysisWorker started.");

            await foreach (Guid sessionTurnId in
                this.queue.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await ProcessTurnAsync(sessionTurnId, stoppingToken);
                }
                catch (Exception exception)
                {
                    this.logger.LogError(
                        exception,
                        "[ANALYTICS ENGINE] Unhandled error processing turn {TurnId}.",
                        sessionTurnId);
                }
            }

            this.logger.LogInformation("[ANALYTICS ENGINE] FeedbackAnalysisWorker stopped.");
        }

        private async Task ProcessTurnAsync(
            Guid sessionTurnId,
            CancellationToken cancellationToken)
        {
            this.logger.LogInformation(
                "[ANALYSIS TRIGGERED] Processing SessionTurn {TurnId}.", sessionTurnId);

            await using AsyncServiceScope scope = this.scopeFactory.CreateAsyncScope();
            var storageBroker = scope.ServiceProvider.GetRequiredService<IStorageBroker>();

            SessionTurn turn =
                await storageBroker.SelectSessionTurnByIdAsync(sessionTurnId);

            if (turn is null)
            {
                this.logger.LogWarning(
                    "[ANALYTICS ENGINE] SessionTurn {TurnId} not found — skipping.",
                    sessionTurnId);

                return;
            }

            if (string.IsNullOrWhiteSpace(turn.UserResponse))
            {
                this.logger.LogInformation(
                    "[ANALYTICS ENGINE] SessionTurn {TurnId} has no user response — skipping.",
                    sessionTurnId);

                return;
            }

            GeminiAnalysisResult result =
                await CallGeminiTextAsync(turn, cancellationToken);

            if (result is null)
            {
                return;
            }

            var feedbackInsight = new FeedbackInsight
            {
                Id = Guid.NewGuid(),
                SessionTurnId = sessionTurnId,
                TraitName = result.TraitName ?? "General",
                Score = result.Score,
                WeakPhraseQuote = result.WeakPhraseQuote ?? string.Empty,
                RefactoredSuggestion = result.RefactoredSuggestion ?? string.Empty,
                GeneralFeedback = result.GeneralFeedback ?? string.Empty,
                TimestampOffset = TimeSpan.Zero,
                CreatedDate = DateTimeOffset.UtcNow
            };

            await storageBroker.InsertFeedbackInsightAsync(feedbackInsight);

            // Link the turn back to its insight
            turn.FeedbackInsightId = feedbackInsight.Id;
            await storageBroker.UpdateSessionTurnAsync(turn);

            this.logger.LogInformation(
                "[ANALYSIS SAVED] FeedbackInsight {InsightId} saved for turn {TurnId}. " +
                "Trait={Trait} Score={Score}",
                feedbackInsight.Id, sessionTurnId,
                feedbackInsight.TraitName, feedbackInsight.Score);
        }

        private async Task<GeminiAnalysisResult> CallGeminiTextAsync(
            SessionTurn turn,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(this.apiKey))
            {
                this.logger.LogWarning(
                    "[ANALYTICS ENGINE] GEMINI_API_KEY is not configured; skipping feedback analysis for turn {TurnId}.",
                    turn.Id);

                return null;
            }

            string userPrompt =
                $"Interviewer question: {turn.InterviewerQuestion}\n\n" +
                $"Candidate answer: {turn.UserResponse}";

            var requestBody = new
            {
                system_instruction = new
                {
                    parts = new[] { new { text = AnalysisSystemPrompt } }
                },
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[] { new { text = userPrompt } }
                    }
                },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    temperature = 0.3
                }
            };

            using HttpClient httpClient = this.httpClientFactory.CreateClient("GeminiText");

            string url = string.Format(GeminiTextUrlFormat, this.apiKey);

            HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                url, requestBody, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                string body = await response.Content.ReadAsStringAsync(cancellationToken);

                this.logger.LogError(
                    "[ANALYTICS ENGINE] Gemini text API returned {Status}: {Body}",
                    (int)response.StatusCode, body);

                return null;
            }

            string json = await response.Content.ReadAsStringAsync(cancellationToken);

            // Gemini wraps the answer inside candidates[0].content.parts[0].text
            using JsonDocument doc = JsonDocument.Parse(json);

            string candidateText = doc
                .RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            if (string.IsNullOrWhiteSpace(candidateText))
            {
                this.logger.LogWarning(
                    "[ANALYTICS ENGINE] Gemini text returned empty candidate text for turn {TurnId}.",
                    turn.Id);

                return null;
            }

            // Strip markdown fences if Gemini ignores responseMimeType
            string cleaned = candidateText.Trim();

            if (cleaned.StartsWith("```"))
            {
                int start = cleaned.IndexOf('{');
                int end = cleaned.LastIndexOf('}');

                if (start >= 0 && end > start)
                {
                    cleaned = cleaned[start..(end + 1)];
                }
            }

            GeminiAnalysisResult result =
                JsonSerializer.Deserialize<GeminiAnalysisResult>(
                    cleaned,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return result;
        }

        private sealed class GeminiAnalysisResult
        {
            [JsonPropertyName("traitName")]
            public string TraitName { get; set; }

            [JsonPropertyName("score")]
            public int Score { get; set; }

            [JsonPropertyName("weakPhraseQuote")]
            public string WeakPhraseQuote { get; set; }

            [JsonPropertyName("refactoredSuggestion")]
            public string RefactoredSuggestion { get; set; }

            [JsonPropertyName("generalFeedback")]
            public string GeneralFeedback { get; set; }
        }
    }
}
