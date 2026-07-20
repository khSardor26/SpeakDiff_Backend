// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.Companies;

namespace SpeakDiff.Api.Services.Foundations.Companies
{
    public partial class CompanyService
    {
        private void ValidateCompanyOnAdd(Company company)
        {
            ValidateCompanyIsNotNull(company);

            Validate(
                (Rule: IsInvalid(company.Id), Parameter: nameof(Company.Id)),
                (Rule: IsInvalid(company.Name), Parameter: nameof(Company.Name)));
        }

        private void ValidateCompanyOnModify(Company company)
        {
            ValidateCompanyIsNotNull(company);

            Validate(
                (Rule: IsInvalid(company.Id), Parameter: nameof(Company.Id)),
                (Rule: IsInvalid(company.Name), Parameter: nameof(Company.Name)));
        }

        private static void ValidateCompanyId(Guid companyId) =>
            Validate((Rule: IsInvalid(companyId), Parameter: nameof(Company.Id)));

        private static void ValidateStorageCompany(Company maybeCompany, Guid companyId)
        {
            if (maybeCompany is null)
                throw new NotFoundException($"Company with id:{companyId} not found.");
        }

        private static void ValidateCompanyIsNotNull(Company company)
        {
            if (company is null)
                throw new ValidationException("Company is null.");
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
