// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Brokers.DateTimes;
using SpeakDiff.Api.Brokers.Loggings;
using SpeakDiff.Api.Brokers.Storages;
using SpeakDiff.Api.Models.Foundations.FeedbackInsights;

namespace SpeakDiff.Api.Services.Foundations.FeedbackInsights
{
    public partial class FeedbackInsightService : IFeedbackInsightService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public FeedbackInsightService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<FeedbackInsight> AddFeedbackInsightAsync(FeedbackInsight feedbackInsight) =>
        TryCatch(async () =>
        {
            ValidateFeedbackInsightOnAdd(feedbackInsight);

            feedbackInsight.CreatedDate = this.dateTimeBroker.GetCurrentDateTimeOffset();
            return await this.storageBroker.InsertFeedbackInsightAsync(feedbackInsight);
        });

        public IQueryable<FeedbackInsight> RetrieveAllFeedbackInsights() =>
        TryCatch(() => this.storageBroker.SelectAllFeedbackInsights());

        public ValueTask<FeedbackInsight> RetrieveFeedbackInsightByIdAsync(Guid feedbackInsightId) =>
        TryCatch(async () =>
        {
            ValidateFeedbackInsightId(feedbackInsightId);

            FeedbackInsight maybeFeedbackInsight =
                await this.storageBroker.SelectFeedbackInsightByIdAsync(feedbackInsightId);

            ValidateStorageFeedbackInsight(maybeFeedbackInsight, feedbackInsightId);
            return maybeFeedbackInsight;
        });

        public ValueTask<FeedbackInsight> ModifyFeedbackInsightAsync(FeedbackInsight feedbackInsight) =>
        TryCatch(async () =>
        {
            ValidateFeedbackInsightOnModify(feedbackInsight);

            FeedbackInsight maybeFeedbackInsight =
                await this.storageBroker.SelectFeedbackInsightByIdAsync(feedbackInsight.Id);

            ValidateStorageFeedbackInsight(maybeFeedbackInsight, feedbackInsight.Id);

            feedbackInsight.CreatedDate = maybeFeedbackInsight.CreatedDate;
            return await this.storageBroker.UpdateFeedbackInsightAsync(feedbackInsight);
        });

        public ValueTask<FeedbackInsight> RemoveFeedbackInsightByIdAsync(Guid feedbackInsightId) =>
        TryCatch(async () =>
        {
            ValidateFeedbackInsightId(feedbackInsightId);

            FeedbackInsight maybeFeedbackInsight =
                await this.storageBroker.SelectFeedbackInsightByIdAsync(feedbackInsightId);

            ValidateStorageFeedbackInsight(maybeFeedbackInsight, feedbackInsightId);
            return await this.storageBroker.DeleteFeedbackInsightAsync(maybeFeedbackInsight);
        });
    }
}
