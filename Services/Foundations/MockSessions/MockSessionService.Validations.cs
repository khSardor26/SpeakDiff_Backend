// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.MockSessions;

namespace SpeakDiff.Api.Services.Foundations.MockSessions
{
    public partial class MockSessionService
    {
        private void ValidateMockSessionOnAdd(MockSession mockSession)
        {
            ValidateMockSessionIsNotNull(mockSession);

            Validate(
                (Rule: IsInvalid(mockSession.Id), Parameter: nameof(MockSession.Id)),
                (Rule: IsInvalid(mockSession.UserId), Parameter: nameof(MockSession.UserId)));
        }

        private void ValidateMockSessionOnModify(MockSession mockSession)
        {
            ValidateMockSessionIsNotNull(mockSession);

            Validate(
                (Rule: IsInvalid(mockSession.Id), Parameter: nameof(MockSession.Id)),
                (Rule: IsInvalid(mockSession.UserId), Parameter: nameof(MockSession.UserId)));
        }

        private static void ValidateMockSessionId(Guid mockSessionId) =>
            Validate((Rule: IsInvalid(mockSessionId), Parameter: nameof(MockSession.Id)));

        private static void ValidateStorageMockSession(MockSession maybeMockSession, Guid mockSessionId)
        {
            if (maybeMockSession is null)
                throw new NotFoundException($"MockSession with id:{mockSessionId} not found.");
        }

        private static void ValidateMockSessionIsNotNull(MockSession mockSession)
        {
            if (mockSession is null)
                throw new ValidationException("MockSession is null.");
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Value is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var validationException = new ValidationException();

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    validationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            validationException.ThrowIfContainsErrors();
        }
    }
}
