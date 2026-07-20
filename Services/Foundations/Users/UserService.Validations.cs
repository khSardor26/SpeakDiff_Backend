// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Users;
namespace SpeakDiff.Api.Services.Foundations.Users
{
    public partial class UserService
    {
        // NOTE: CreatedDate / UpdatedDate are NOT validated here because they are
        // owned by the SERVER, not the client. A profile-update request only sends
        // profile fields (name, gender, etc.); the service stamps the dates itself
        // in ModifyUserAsync. So we only check the things the client must provide.
        private void ValidateUserOnModify(ApplicationUser user)
        {
            ValidateUserIsNotNull(user);

            Validate(
                (Rule: IsInvalid(user.Id),
                Parameter: nameof(ApplicationUser.Id)),

                (Rule: IsInvalid(user.Gender),
                Parameter: nameof(ApplicationUser.Gender)));
        }

        private static void ValidateUserId(Guid userId) =>
            Validate((Rule: IsInvalid(userId), Parameter: nameof(ApplicationUser.Id)));

        private static void ValidateStorageUser(ApplicationUser maybeUser, Guid userId)
        {
            if (maybeUser is null)
                throw new NotFoundException($"User with id:{userId} not found");
        }

        private static void ValidateUserIsNotNull(ApplicationUser user)
        {
            if (user is null)
                throw new ValidationException("User is null");
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(Gender gender) => new
        {
            Condition = Enum.IsDefined(typeof(Gender), gender) is false,
            Message = "Gender is not recognized"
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
