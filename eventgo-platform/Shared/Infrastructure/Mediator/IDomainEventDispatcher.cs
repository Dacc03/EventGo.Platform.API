using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using eventgo_platform.Shared.Domain.Model.Events;

namespace eventgo_platform.Shared.Infrastructure.Mediator;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}
