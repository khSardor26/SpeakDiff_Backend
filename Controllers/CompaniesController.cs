// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Foundations.Companies;
using SpeakDiff.Api.Services.Foundations.Companies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace SpeakDiff.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService companyService;

        public CompaniesController(ICompanyService companyService) =>
            this.companyService = companyService;

        [HttpPost]
        public async ValueTask<ActionResult<Company>> PostCompanyAsync(Company company)
        {
            Company addedCompany = await this.companyService.AddCompanyAsync(company);
            return new CreatedObjectResult(addedCompany);
        }

        [HttpGet]
        [EnableQuery]
        public ActionResult<IQueryable<Company>> GetAllCompanies() =>
            Ok(this.companyService.RetrieveAllCompanies());

        [HttpGet("{companyId}")]
        public async ValueTask<ActionResult<Company>> GetCompanyByIdAsync(Guid companyId)
        {
            Company company = await this.companyService.RetrieveCompanyByIdAsync(companyId);
            return Ok(company);
        }

        [HttpPut]
        public async ValueTask<ActionResult<Company>> PutCompanyAsync(Company company)
        {
            Company modifiedCompany = await this.companyService.ModifyCompanyAsync(company);
            return Ok(modifiedCompany);
        }

        [HttpDelete("{companyId}")]
        public async ValueTask<ActionResult<Company>> DeleteCompanyByIdAsync(Guid companyId)
        {
            Company deletedCompany = await this.companyService.RemoveCompanyByIdAsync(companyId);
            return Ok(deletedCompany);
        }
    }
}
