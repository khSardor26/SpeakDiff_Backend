// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using SpeakDiff.Api.Models.Foundations.SessionTurns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SpeakDiff.Api.Brokers.Storages.Configurations
{
    public class SessionTurnConfiguration : IEntityTypeConfiguration<SessionTurn>
    {
        public void Configure(EntityTypeBuilder<SessionTurn> builder)
        {
            builder.HasKey(turn => turn.Id);

            builder.Property(turn => turn.MockSessionId)
                .IsRequired();

            builder.Property(turn => turn.SortOrder)
                .IsRequired();

            builder.Property(turn => turn.InterviewerQuestion)
                .IsRequired(false);

            builder.Property(turn => turn.InterviewerTimestamp)
                .IsRequired(false)
                .HasMaxLength(20);

            builder.Property(turn => turn.UserResponse)
                .IsRequired(false);

            builder.Property(turn => turn.UserTimestamp)
                .IsRequired(false)
                .HasMaxLength(20);

            // Nullable polling flag — null = analysis still pending.
            builder.Property(turn => turn.FeedbackInsightId)
                .IsRequired(false);
        }
    }
}
