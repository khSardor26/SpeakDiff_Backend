// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using SpeakDiff.Api.Models.Foundations.FeedbackInsights;
using SpeakDiff.Api.Models.Foundations.SessionTurns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SpeakDiff.Api.Brokers.Storages.Configurations
{
    public class FeedbackInsightConfiguration : IEntityTypeConfiguration<FeedbackInsight>
    {
        public void Configure(EntityTypeBuilder<FeedbackInsight> builder)
        {
            builder.HasKey(insight => insight.Id);

            builder.Property(insight => insight.TraitName)
                .IsRequired(false)
                .HasMaxLength(200);

            builder.Property(insight => insight.Score)
                .IsRequired();

            builder.Property(insight => insight.WeakPhraseQuote)
                .IsRequired(false);

            builder.Property(insight => insight.RefactoredSuggestion)
                .IsRequired(false);

            builder.Property(insight => insight.GeneralFeedback)
                .IsRequired(false);

            builder.Property(insight => insight.TimestampOffset)
                .IsRequired();

            builder.Property(insight => insight.CreatedDate)
                .IsRequired();

            // 1-to-1: FeedbackInsight owns the FK (SessionTurnId).
            // A unique index on SessionTurnId enforces the one-to-one constraint
            // at the database level.
            builder.HasOne(insight => insight.SessionTurn)
                .WithOne(turn => turn.FeedbackInsight)
                .HasForeignKey<FeedbackInsight>(insight => insight.SessionTurnId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(insight => insight.SessionTurnId)
                .IsUnique();
        }
    }
}
