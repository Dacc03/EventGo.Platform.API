using System;

namespace eventgo_platform.Shared.Application.Interfaces;

/// <summary>
/// Abstraction over system clock to improve testability.
/// </summary>
public interface IClock
{
    DateTime UtcNow { get; }
}
