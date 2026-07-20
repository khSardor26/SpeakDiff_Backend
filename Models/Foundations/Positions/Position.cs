// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using SpeakDiff.Api.Models.Foundations.Companies;

namespace SpeakDiff.Api.Models.Foundations.Positions
{
    public class Position
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public string Title { get; set; }
        public Level Level { get; set; }
        public string ShortDescription { get; set; }
        public string ContextualDescription { get; set; }
        public string EstimatedSalary { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset UpdatedDate { get; set; }

        public Company Company { get; set; }
    }

    public enum Level
    {
        Associate,
        Middle,
        Senior,
        SeniorPlus
    }
}
