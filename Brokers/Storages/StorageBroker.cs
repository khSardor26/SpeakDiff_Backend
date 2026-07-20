// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial class StorageBroker
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IStorageBroker
    {
        private readonly IConfiguration configuration;

        public StorageBroker(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = this.configuration
                .GetConnectionString(name: "DefaultConnection");

            optionsBuilder
                .ConfigureWarnings(warnings =>
                    warnings.Ignore(RelationalEventId.PendingModelChangesWarning))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                .UseNpgsql(connectionString);
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(
                new Configurations.ApplicationUserConfiguration());

            modelBuilder.ApplyConfiguration(
                new Configurations.CompanyConfiguration());

            modelBuilder.ApplyConfiguration(
                new Configurations.PositionConfiguration());

            modelBuilder.ApplyConfiguration(
                new Configurations.MockSessionConfiguration());

            modelBuilder.ApplyConfiguration(
                new Configurations.SessionTurnConfiguration());

            modelBuilder.ApplyConfiguration(
                new Configurations.FeedbackInsightConfiguration());
        }

        // NOTE (junior devs): the DbContext is configured with NoTracking (see
        // OnConfiguring), which is great for reads but means writes need an
        // explicit entity State. After saving we Detach the entity so this
        // context instance holds no leftover state — important because a scoped
        // context can be reused for several writes within one request/session.
        //
        // IMPORTANT: we use Add(@object) here instead of manually setting
        // Entry(@object).State = EntityState.Added. Add() walks the ENTIRE
        // entity graph and correctly marks any related/owned data as Added too.
        // Setting .State directly on just the root entry does not reliably
        // cascade into nested navigations, which can silently leave required
        // columns out of the INSERT statement.
        public async ValueTask<T> InsertAsync<T>(T @object) where T : class
        {
            this.Add(@object);
            await this.SaveChangesAsync();
            DetachEntity(@object);

            return @object;
        }

        private IQueryable<T> SelectAll<T>() where T : class =>
            this.Set<T>();

        public async ValueTask<ApplicationUser> SelectUserByEmailAsync(string email) =>
            await this.Users.FirstOrDefaultAsync(user => user.Email == email);

        private async ValueTask<T> SelectAsync<T>(params object[] objectIds) where T : class =>
            await this.FindAsync<T>(objectIds);

        private async ValueTask<T> UpdateAsync<T>(T @object)
        {
            this.Entry(@object).State = EntityState.Modified;
            await this.SaveChangesAsync();
            DetachEntity(@object);

            return @object;
        }

        private async ValueTask<T> DeleteAsync<T>(T @object)
        {
            this.Entry(@object).State = EntityState.Deleted;
            await this.SaveChangesAsync();
            DetachEntity(@object);

            return @object;
        }

        private void DetachEntity<T>(T @object) =>
            this.Entry(@object).State = EntityState.Detached;
    }
}
