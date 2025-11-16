using System;

namespace eventgo_platform.Shared.Domain.Model.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
