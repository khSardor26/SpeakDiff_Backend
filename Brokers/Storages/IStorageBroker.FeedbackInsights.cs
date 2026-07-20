// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.FeedbackInsights;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<FeedbackInsight> InsertFeedbackInsightAsync(FeedbackInsight feedbackInsight);
        IQueryable<FeedbackInsight> SelectAllFeedbackInsights();
        ValueTask<FeedbackInsight> SelectFeedbackInsightByIdAsync(Guid feedbackInsightId);
        ValueTask<FeedbackInsight> UpdateFeedbackInsightAsync(FeedbackInsight feedbackInsight);
        ValueTask<FeedbackInsight> DeleteFeedbackInsightAsync(FeedbackInsight feedbackInsight);
    }
}
