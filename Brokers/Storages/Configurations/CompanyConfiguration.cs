// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using SpeakDiff.Api.Models.Foundations.Companies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SpeakDiff.Api.Brokers.Storages.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.HasKey(company => company.Id);

            builder.Property(company => company.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(company => company.Tier)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(company => company.Description)
                .IsRequired(false);

            builder.Property(company => company.AmountOfEmployees)
                .IsRequired(false)
                .HasMaxLength(100);

            builder.Property(company => company.CreatedDate)
                .IsRequired();

            builder.Property(company => company.UpdatedDate)
                .IsRequired();

            builder.HasMany(company => company.Positions)
                .WithOne(position => position.Company)
                .HasForeignKey(position => position.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
