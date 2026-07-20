// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using SpeakDiff.Api.Models.Common.Exceptions;
using SpeakDiff.Api.Models.Foundations.Positions;

namespace SpeakDiff.Api.Services.Foundations.Positions
{
    public partial class PositionService
    {
        private delegate ValueTask<Position> ReturningPositionFunction();
        private delegate IQueryable<Position> ReturningPositionsFunction();

        private async ValueTask<Position> TryCatch(ReturningPositionFunction returningPositionFunction)
        {
            try
            {
                return await returningPositionFunction();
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

        private IQueryable<Position> TryCatch(ReturningPositionsFunction returningPositionsFunction)
        {
            try
            {
                return returningPositionsFunction();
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
