// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.FeedbackInsights;

namespace SpeakDiff.Api.Services.Foundations.FeedbackInsights
{
    public interface IFeedbackInsightService
    {
        ValueTask<FeedbackInsight> AddFeedbackInsightAsync(FeedbackInsight feedbackInsight);
        IQueryable<FeedbackInsight> RetrieveAllFeedbackInsights();
        ValueTask<FeedbackInsight> RetrieveFeedbackInsightByIdAsync(Guid feedbackInsightId);
        ValueTask<FeedbackInsight> ModifyFeedbackInsightAsync(FeedbackInsight feedbackInsight);
        ValueTask<FeedbackInsight> RemoveFeedbackInsightByIdAsync(Guid feedbackInsightId);
    }
}
