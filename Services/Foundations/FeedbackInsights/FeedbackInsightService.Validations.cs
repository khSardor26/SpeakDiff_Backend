// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.FeedbackInsights;

namespace SpeakDiff.Api.Services.Foundations.FeedbackInsights
{
    public partial class FeedbackInsightService
    {
        private void ValidateFeedbackInsightOnAdd(FeedbackInsight feedbackInsight)
        {
            ValidateFeedbackInsightIsNotNull(feedbackInsight);

            Validate(
                (Rule: IsInvalid(feedbackInsight.Id), Parameter: nameof(FeedbackInsight.Id)),
                (Rule: IsInvalid(feedbackInsight.SessionTurnId), Parameter: nameof(FeedbackInsight.SessionTurnId)));
        }

        private void ValidateFeedbackInsightOnModify(FeedbackInsight feedbackInsight)
        {
            ValidateFeedbackInsightIsNotNull(feedbackInsight);

            Validate(
                (Rule: IsInvalid(feedbackInsight.Id), Parameter: nameof(FeedbackInsight.Id)),
                (Rule: IsInvalid(feedbackInsight.SessionTurnId), Parameter: nameof(FeedbackInsight.SessionTurnId)));
        }

        private static void ValidateFeedbackInsightId(Guid feedbackInsightId) =>
            Validate((Rule: IsInvalid(feedbackInsightId), Parameter: nameof(FeedbackInsight.Id)));

        private static void ValidateStorageFeedbackInsight(FeedbackInsight maybeFeedbackInsight, Guid feedbackInsightId)
        {
            if (maybeFeedbackInsight is null)
                throw new NotFoundException($"FeedbackInsight with id:{feedbackInsightId} not found.");
        }

        private static void ValidateFeedbackInsightIsNotNull(FeedbackInsight feedbackInsight)
        {
            if (feedbackInsight is null)
                throw new ValidationException("FeedbackInsight is null.");
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var validationException = new ValidationException();

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                    validationException.UpsertDataList(key: parameter, value: rule.Message);
            }

            validationException.ThrowIfContainsErrors();
        }
    }
}
