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
using SpeakDiff.Api.Models.Foundations.Companies;

namespace SpeakDiff.Api.Services.Foundations.Companies
{
    public partial class CompanyService : ICompanyService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public CompanyService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Company> AddCompanyAsync(Company company) =>
        TryCatch(async () =>
        {
            ValidateCompanyOnAdd(company);

            DateTimeOffset now = this.dateTimeBroker.GetCurrentDateTimeOffset();
            company.CreatedDate = now;
            company.UpdatedDate = now;

            return await this.storageBroker.InsertCompanyAsync(company);
        });

        public IQueryable<Company> RetrieveAllCompanies() =>
        TryCatch(() => this.storageBroker.SelectAllCompanies());

        public ValueTask<Company> RetrieveCompanyByIdAsync(Guid companyId) =>
        TryCatch(async () =>
        {
            ValidateCompanyId(companyId);

            Company maybeCompany =
                await this.storageBroker.SelectCompanyByIdAsync(companyId);

            ValidateStorageCompany(maybeCompany, companyId);

            return maybeCompany;
        });

        public ValueTask<Company> ModifyCompanyAsync(Company company) =>
        TryCatch(async () =>
        {
            ValidateCompanyOnModify(company);

            Company maybeCompany =
                await this.storageBroker.SelectCompanyByIdAsync(company.Id);

            ValidateStorageCompany(maybeCompany, company.Id);

            company.CreatedDate = maybeCompany.CreatedDate;
            company.UpdatedDate = this.dateTimeBroker.GetCurrentDateTimeOffset();

            return await this.storageBroker.UpdateCompanyAsync(company);
        });

        public ValueTask<Company> RemoveCompanyByIdAsync(Guid companyId) =>
        TryCatch(async () =>
        {
            ValidateCompanyId(companyId);

            Company maybeCompany =
                await this.storageBroker.SelectCompanyByIdAsync(companyId);

            ValidateStorageCompany(maybeCompany, companyId);

            return await this.storageBroker.DeleteCompanyAsync(maybeCompany);
        });
    }
}
