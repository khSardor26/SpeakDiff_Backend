// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Text.Json.Serialization;
using SpeakDiff.Api.Models.Foundations.FeedbackInsights;
using SpeakDiff.Api.Models.Foundations.MockSessions;

namespace SpeakDiff.Api.Models.Foundations.SessionTurns
{
    public class SessionTurn
    {
        public Guid Id { get; set; }
        public Guid MockSessionId { get; set; }

        // [JsonIgnore]: this is the back-reference EF wires up when a
        // MockSession is loaded with .Include(s => s.Turns). Without
        // ignoring it, serializing a session walks
        // session -> turns -> turn.MockSession -> session -> turns -> ...
        // forever, and System.Text.Json throws "a possible object cycle was
        // detected" once it hits the depth cap. The API response only ever
        // needs the forward direction (session -> turns), so the caller can
        // still get to MockSessionId without this navigation.
        [JsonIgnore]
        public MockSession MockSession { get; set; }

        public int SortOrder { get; set; }

        public string InterviewerQuestion { get; set; }
        public string InterviewerTimestamp { get; set; }

        public string UserResponse { get; set; }
        public string UserTimestamp { get; set; }

        // Lightweight polling flag: set to the FeedbackInsight id once the
        // background analysis worker finishes processing this turn.
        // Null means analysis is still pending.
        public Guid? FeedbackInsightId { get; set; }

        // Real 1-to-1 navigation; the FK lives on the FeedbackInsight side.
        public FeedbackInsight FeedbackInsight { get; set; }
    }
}
