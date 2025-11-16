using System;
using Cortex.Mediator.Notifications;

namespace eventgo_platform.Shared.Domain.Model.Events;

public interface IDomainEvent : INotification
{
    DateTime OccurredOn { get; }
}
