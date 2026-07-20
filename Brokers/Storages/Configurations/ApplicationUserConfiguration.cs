// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using SpeakDiff.Api.Models.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SpeakDiff.Api.Brokers.Storages.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(user => user.FirstName)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(user => user.LastName)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(user => user.Location)
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(user => user.Birthdate)
                .IsRequired(false);

            builder.Property(user => user.Gender)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(user => user.LinkedIn)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(user => user.GitHub)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(user => user.CreatedDate)
                .IsRequired();

            builder.Property(user => user.UpdatedDate)
                .IsRequired();
        }
    }
}
