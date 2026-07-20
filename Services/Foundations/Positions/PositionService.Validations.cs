// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.Positions;

namespace SpeakDiff.Api.Services.Foundations.Positions
{
    public partial class PositionService
    {
        private void ValidatePositionOnAdd(Position position)
        {
            ValidatePositionIsNotNull(position);

            Validate(
                (Rule: IsInvalid(position.Id), Parameter: nameof(Position.Id)),
                (Rule: IsInvalid(position.CompanyId), Parameter: nameof(Position.CompanyId)),
                (Rule: IsInvalid(position.Title), Parameter: nameof(Position.Title)));
        }

        private void ValidatePositionOnModify(Position position)
        {
            ValidatePositionIsNotNull(position);

            Validate(
                (Rule: IsInvalid(position.Id), Parameter: nameof(Position.Id)),
                (Rule: IsInvalid(position.CompanyId), Parameter: nameof(Position.CompanyId)),
                (Rule: IsInvalid(position.Title), Parameter: nameof(Position.Title)));
        }

        private static void ValidatePositionId(Guid positionId) =>
            Validate((Rule: IsInvalid(positionId), Parameter: nameof(Position.Id)));

        private static void ValidateStoragePosition(Position maybePosition, Guid positionId)
        {
            if (maybePosition is null)
                throw new NotFoundException($"Position with id:{positionId} not found.");
        }

        private static void ValidatePositionIsNotNull(Position position)
        {
            if (position is null)
                throw new ValidationException("Position is null.");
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
