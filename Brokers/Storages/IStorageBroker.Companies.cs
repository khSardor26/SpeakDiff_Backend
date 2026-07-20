// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.Companies;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<Company> InsertCompanyAsync(Company company);
        IQueryable<Company> SelectAllCompanies();
        ValueTask<Company> SelectCompanyByIdAsync(Guid companyId);
        ValueTask<Company> UpdateCompanyAsync(Company company);
        ValueTask<Company> DeleteCompanyAsync(Company company);
    }
}
