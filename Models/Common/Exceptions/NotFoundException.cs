using System;
using Xeptions;

namespace SpeakDiff.Api.Models.Common.Exceptions;
public class NotFoundException : Xeption
{
    public NotFoundException(string message)
        : base(message)
    { }

    public NotFoundException(string message, Exception innerException)
        : base(message, innerException)
    { }
    
}
