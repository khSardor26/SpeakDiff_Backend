// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

#nullable enable
using System;
using System.Collections.Generic;
using SpeakDiff.Api.Models.Foundations.MockSessions;
using Microsoft.AspNetCore.Identity;

namespace SpeakDiff.Api.Models.Users
{
    public sealed class ApplicationUser : IdentityUser<Guid>
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Location { get; set; }
        public DateTimeOffset? Birthdate { get; set; }
        public Gender Gender { get; set; }

        public string? LinkedIn { get; set; }
        public string? GitHub { get; set; }

        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset UpdatedDate { get; set; }

        public ICollection<MockSession> MockSessions { get; set; } = new List<MockSession>();
    }

    public enum Gender
    {
        Male,
        Female,
        PreferNotToSay
    }
}
