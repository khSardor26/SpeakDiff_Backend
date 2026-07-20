// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Users;

namespace SpeakDiff.Api.Services.Foundations.Users
{
    public partial class UserService
    {
        private delegate ValueTask<ApplicationUser> ReturningUserFunction();
        private delegate IQueryable<ApplicationUser> ReturningUsersFunction();

        private async ValueTask<ApplicationUser> TryCatch(
            ReturningUserFunction returningUserFunction)
        {
            try
            {
                return await returningUserFunction();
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

        private IQueryable<ApplicationUser> TryCatch(
            ReturningUsersFunction returningUsersFunction)
        {
            try
            {
                return returningUsersFunction();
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
