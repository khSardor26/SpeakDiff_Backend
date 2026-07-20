// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using SpeakDiff.Api.Models.Foundations.MockSessions;
using SpeakDiff.Api.Models.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SpeakDiff.Api.Brokers.Storages.Configurations
{
    public class MockSessionConfiguration : IEntityTypeConfiguration<MockSession>
    {
        public void Configure(EntityTypeBuilder<MockSession> builder)
        {
            builder.HasKey(session => session.Id);

            builder.Property(session => session.UserId)
                .IsRequired();

            // Company is stored as a plain Guid column — no FK navigation.
            // Non-nullable by default since the field is Guid (not Guid?).
            builder.Property(session => session.Company)
                .IsRequired();

            builder.Property(session => session.Title)
                .IsRequired(false)
                .HasMaxLength(300);

            builder.Property(session => session.Transcript)
                .IsRequired(false);

            builder.Property(session => session.DurationInMinutes)
                .IsRequired();

            builder.Property(session => session.CreatedDate)
                .IsRequired();

            builder.Property(session => session.UpdatedDate)
                .IsRequired();

            // Wire UserId → AspNetUsers. Without this explicit mapping EF
            // would create a shadow "ApplicationUserId" FK column alongside the
            // real UserId scalar, producing a duplicate FK.
            builder.HasOne<ApplicationUser>()
                .WithMany(user => user.MockSessions)
                .HasForeignKey(session => session.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(session => session.Turns)
                .WithOne(turn => turn.MockSession)
                .HasForeignKey(turn => turn.MockSessionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
