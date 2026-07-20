// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.SessionTurns;

namespace SpeakDiff.Api.Services.Foundations.SessionTurns
{
    public partial class SessionTurnService
    {
        private void ValidateSessionTurnOnAdd(SessionTurn sessionTurn)
        {
            ValidateSessionTurnIsNotNull(sessionTurn);

            Validate(
                (Rule: IsInvalid(sessionTurn.Id), Parameter: nameof(SessionTurn.Id)),
                (Rule: IsInvalid(sessionTurn.MockSessionId), Parameter: nameof(SessionTurn.MockSessionId)));
        }

        private void ValidateSessionTurnOnModify(SessionTurn sessionTurn)
        {
            ValidateSessionTurnIsNotNull(sessionTurn);

            Validate(
                (Rule: IsInvalid(sessionTurn.Id), Parameter: nameof(SessionTurn.Id)),
                (Rule: IsInvalid(sessionTurn.MockSessionId), Parameter: nameof(SessionTurn.MockSessionId)));
        }

        private static void ValidateSessionTurnId(Guid sessionTurnId) =>
            Validate((Rule: IsInvalid(sessionTurnId), Parameter: nameof(SessionTurn.Id)));

        private static void ValidateStorageSessionTurn(SessionTurn maybeSessionTurn, Guid sessionTurnId)
        {
            if (maybeSessionTurn is null)
                throw new NotFoundException($"SessionTurn with id:{sessionTurnId} not found.");
        }

        private static void ValidateSessionTurnIsNotNull(SessionTurn sessionTurn)
        {
            if (sessionTurn is null)
                throw new ValidationException("SessionTurn is null.");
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
