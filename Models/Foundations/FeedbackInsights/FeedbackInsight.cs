// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Text.Json.Serialization;
using SpeakDiff.Api.Models.Foundations.SessionTurns;

namespace SpeakDiff.Api.Models.Foundations.FeedbackInsights
{
    public class FeedbackInsight
    {
        public Guid Id { get; set; }

        // Unique FK — the 1-to-1 relationship with SessionTurn is enforced here.
        public Guid SessionTurnId { get; set; }

        // [JsonIgnore]: same reason as SessionTurn.MockSession above — this is
        // the back-reference (feedback -> turn -> feedback -> turn -> ...)
        // that would otherwise cause a JSON serialization cycle when a
        // session's turns are loaded together with their feedback.
        [JsonIgnore]
        public SessionTurn SessionTurn { get; set; }

        public string TraitName { get; set; }
        public int Score { get; set; }
        public string WeakPhraseQuote { get; set; }
        public string RefactoredSuggestion { get; set; }
        public string GeneralFeedback { get; set; }
        public TimeSpan TimestampOffset { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
