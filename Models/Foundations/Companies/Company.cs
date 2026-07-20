// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using SpeakDiff.Api.Models.Foundations.Positions;

namespace SpeakDiff.Api.Models.Foundations.Companies
{
    public class Company
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public CompanyTier Tier { get; set; }
        public string Description { get; set; }
        public string AmountOfEmployees { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset UpdatedDate { get; set; }

        public ICollection<Position> Positions { get; set; } = new List<Position>();
    }

    public enum CompanyTier
    {
        BigTech,
        BTier
    }
}
