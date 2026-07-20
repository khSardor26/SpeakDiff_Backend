using System;
using Xeptions;

namespace SpeakDiff.Api.Models.Common.Exceptions
{
    public class ServiceException : Xeption
    {
        public ServiceException(Exception innerException) :
            base(
            message: "Service error occured, contact support.",
            innerException: innerException)
        {}
    }
}
