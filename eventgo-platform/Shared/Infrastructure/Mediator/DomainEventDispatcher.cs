using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cortex.Mediator;
using eventgo_platform.Shared.Domain.Model.Events;

namespace eventgo_platform.Shared.Infrastructure.Mediator;

public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly ICortexMediator _mediator;

    public DomainEventDispatcher(ICortexMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in events)
        {
            await _mediator.PublishAsync(domainEvent, cancellationToken);
        }
    }
}
