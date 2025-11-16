using System;
using System.Collections.Generic;
using eventgo_platform.Shared.Domain.Model.Events;

namespace eventgo_platform.Shared.Domain.Model.Entities;

public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}

public interface IAuditableEntity
{
    DateTime CreatedAt { get; }
    DateTime UpdatedAt { get; }
    void SetCreatedAt(DateTime timestamp);
    void SetUpdatedAt(DateTime timestamp);
}

public abstract class BaseEntity<TId> : IHasDomainEvents, IAuditableEntity
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public TId Id { get; protected set; } = default!;
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public void AddDomainEvent(IDomainEvent @event)
    {
        ArgumentNullException.ThrowIfNull(@event);
        _domainEvents.Add(@event);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    public void SetCreatedAt(DateTime timestamp)
    {
        CreatedAt = timestamp;
    }

    public void SetUpdatedAt(DateTime timestamp)
    {
        UpdatedAt = timestamp;
    }
}
