// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.FeedbackInsights;

namespace SpeakDiff.Api.Services.Foundations.FeedbackInsights
{
    public partial class FeedbackInsightService
    {
        private delegate ValueTask<FeedbackInsight> ReturningFeedbackInsightFunction();
        private delegate IQueryable<FeedbackInsight> ReturningFeedbackInsightsFunction();

        private async ValueTask<FeedbackInsight> TryCatch(ReturningFeedbackInsightFunction fn)
        {
            try
            {
                return await fn();
            }
            catch (ValidationException validationException)
            {
                this.loggingBroker.LogError(validationException);
                throw;
            }
            catch (NotFoundException notFoundException)
            {
                this.loggingBroker.LogError(notFoundException);
                throw;
            }
            catch (Exception exception)
            {
                var serviceException = new ServiceException(exception);
                this.loggingBroker.LogError(serviceException);
                throw serviceException;
            }
        }

        private IQueryable<FeedbackInsight> TryCatch(ReturningFeedbackInsightsFunction fn)
        {
            try
            {
                return fn();
            }
            catch (Exception exception)
            {
                var serviceException = new ServiceException(exception);
                this.loggingBroker.LogError(serviceException);
                throw serviceException;
            }
        }
    }
}
