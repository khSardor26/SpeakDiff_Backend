// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using SpeakDiff.Api.Models.Foundations.SessionTurns;

namespace SpeakDiff.Api.Models.Foundations.MockSessions
{
    public class MockSession
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        // Company is stored as a plain Guid reference, not a navigation
        // property — the mock session records which company it was for but
        // does not enforce a strict FK relationship at the EF model level.
        public Guid Company { get; set; }

        public string Title { get; set; }
        public string Transcript { get; set; }
        public int DurationInMinutes { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset UpdatedDate { get; set; }

        public ICollection<SessionTurn> Turns { get; set; } = new List<SessionTurn>();
    }
}
