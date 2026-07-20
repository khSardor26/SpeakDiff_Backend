// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.Companies;

namespace SpeakDiff.Api.Services.Foundations.Companies
{
    public interface ICompanyService
    {
        ValueTask<Company> AddCompanyAsync(Company company);
        IQueryable<Company> RetrieveAllCompanies();
        ValueTask<Company> RetrieveCompanyByIdAsync(Guid companyId);
        ValueTask<Company> ModifyCompanyAsync(Company company);
        ValueTask<Company> RemoveCompanyByIdAsync(Guid companyId);
    }
}
