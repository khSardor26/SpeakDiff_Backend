// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.MockSessions;

namespace SpeakDiff.Api.Services.Foundations.MockSessions
{
    public partial class MockSessionService
    {
        private delegate ValueTask<MockSession> ReturningMockSessionFunction();
        private delegate IQueryable<MockSession> ReturningMockSessionsFunction();

        private async ValueTask<MockSession> TryCatch(ReturningMockSessionFunction returningMockSessionFunction)
        {
            try
            {
                return await returningMockSessionFunction();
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

        private IQueryable<MockSession> TryCatch(ReturningMockSessionsFunction returningMockSessionsFunction)
        {
            try
            {
                return returningMockSessionsFunction();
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
