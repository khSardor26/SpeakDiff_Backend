// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.Companies;

namespace SpeakDiff.Api.Services.Foundations.Companies
{
    public partial class CompanyService
    {
        private delegate ValueTask<Company> ReturningCompanyFunction();
        private delegate IQueryable<Company> ReturningCompaniesFunction();

        private async ValueTask<Company> TryCatch(ReturningCompanyFunction returningCompanyFunction)
        {
            try
            {
                return await returningCompanyFunction();
            }
            catch (ValidationException validationException)
            {
                this.loggingBroker.LogError(validationException);
                throw;
            }
            catch (NotFoundException notFoundException)
            {
                this.loggingBroker.LogError(notFoundException);
                throw;
            }
            catch (Exception exception)
            {
                var serviceException = new ServiceException(exception);
                this.loggingBroker.LogError(serviceException);
                throw serviceException;
            }
        }

        private IQueryable<Company> TryCatch(ReturningCompaniesFunction returningCompaniesFunction)
        {
            try
            {
                return returningCompaniesFunction();
            }
            catch (Exception exception)
            {
                var serviceException = new ServiceException(exception);
                this.loggingBroker.LogError(serviceException);
                throw serviceException;
            }
        }
    }
}
