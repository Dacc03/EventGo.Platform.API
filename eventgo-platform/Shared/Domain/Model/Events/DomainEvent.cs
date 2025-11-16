namespace eventgo_platform.Shared.Domain.Model.Events;

public abstract class DomainEvent : IDomainEvent
{
    public DateTime OccurredOn { get; protected set; } = DateTime.UtcNow;
}