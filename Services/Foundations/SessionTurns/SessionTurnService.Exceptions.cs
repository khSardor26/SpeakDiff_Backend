// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.SessionTurns;

namespace SpeakDiff.Api.Services.Foundations.SessionTurns
{
    public partial class SessionTurnService
    {
        private delegate ValueTask<SessionTurn> ReturningSessionTurnFunction();
        private delegate IQueryable<SessionTurn> ReturningSessionTurnsFunction();

        private async ValueTask<SessionTurn> TryCatch(ReturningSessionTurnFunction fn)
        {
            try
            {
                return await fn();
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

        private IQueryable<SessionTurn> TryCatch(ReturningSessionTurnsFunction fn)
        {
            try
            {
                return fn();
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
