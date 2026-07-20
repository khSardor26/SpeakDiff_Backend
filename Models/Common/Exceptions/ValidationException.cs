// ---------------------------------------------------------------
// Copyright (c) Coalition of Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace SpeakDiff.Api.Models.Common.Exceptions
{
    public class ValidationException : Xeption
    {
        public ValidationException(string message)
            : base(message) { }

        public ValidationException(string message, Exception innerException)
            : base(message, innerException) { }

        public ValidationException()
            : base("Validation error occurred, please fix your input and try again.") { }
    }
}
