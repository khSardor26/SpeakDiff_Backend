// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.Companies;
using Microsoft.EntityFrameworkCore;

namespace SpeakDiff.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<Company> Companies { get; set; }

        public async ValueTask<Company> InsertCompanyAsync(Company company) =>
            await InsertAsync(company);

        public IQueryable<Company> SelectAllCompanies() =>
            SelectAll<Company>().AsNoTracking();

        public async ValueTask<Company> SelectCompanyByIdAsync(Guid companyId) =>
            await SelectAsync<Company>(companyId);

        public async ValueTask<Company> UpdateCompanyAsync(Company company) =>
            await UpdateAsync(company);

        public async ValueTask<Company> DeleteCompanyAsync(Company company) =>
            await DeleteAsync(company);
    }
}
