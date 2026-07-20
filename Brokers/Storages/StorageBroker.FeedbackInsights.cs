// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.FeedbackInsights;
using Microsoft.EntityFrameworkCore;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<FeedbackInsight> FeedbackInsights { get; set; }

        public async ValueTask<FeedbackInsight> InsertFeedbackInsightAsync(FeedbackInsight feedbackInsight) =>
            await InsertAsync(feedbackInsight);

        public IQueryable<FeedbackInsight> SelectAllFeedbackInsights() =>
            SelectAll<FeedbackInsight>().AsNoTracking();

        public async ValueTask<FeedbackInsight> SelectFeedbackInsightByIdAsync(Guid feedbackInsightId) =>
            await SelectAsync<FeedbackInsight>(feedbackInsightId);

        public async ValueTask<FeedbackInsight> UpdateFeedbackInsightAsync(FeedbackInsight feedbackInsight) =>
            await UpdateAsync(feedbackInsight);

        public async ValueTask<FeedbackInsight> DeleteFeedbackInsightAsync(FeedbackInsight feedbackInsight) =>
            await DeleteAsync(feedbackInsight);
    }
}
