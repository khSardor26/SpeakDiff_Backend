// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using SpeakDiff.Api.Models.Foundations.Positions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SpeakDiff.Api.Brokers.Storages.Configurations
{
    public class PositionConfiguration : IEntityTypeConfiguration<Position>
    {
        public void Configure(EntityTypeBuilder<Position> builder)
        {
            builder.HasKey(position => position.Id);

            builder.Property(position => position.CompanyId)
                .IsRequired();

            builder.Property(position => position.Title)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(position => position.Level)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(position => position.ShortDescription)
                .IsRequired(false);

            builder.Property(position => position.ContextualDescription)
                .IsRequired(false);

            builder.Property(position => position.EstimatedSalary)
                .IsRequired(false)
                .HasMaxLength(100);

            builder.Property(position => position.CreatedDate)
                .IsRequired();

            builder.Property(position => position.UpdatedDate)
                .IsRequired();
        }
    }
}
