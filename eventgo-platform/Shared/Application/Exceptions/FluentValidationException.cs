using System.Collections.Generic;
using System.Linq;
using FluentValidation.Results;

namespace eventgo_platform.Shared.Application.Exceptions;

public class FluentValidationException : ApplicationException
{
    public IReadOnlyList<ValidationFailure> Errors { get; }

    public FluentValidationException(IEnumerable<ValidationFailure> failures)
        : base("One or more validation failures have occurred.")
    {
        Errors = failures.ToList();
    }
}
