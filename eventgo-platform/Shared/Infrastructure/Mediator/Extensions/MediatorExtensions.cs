using Cortex.Mediator;
using Microsoft.Extensions.DependencyInjection;
using eventgo_platform.Shared.Domain.Model.Events;
using eventgo_platform.Shared.Infrastructure.Mediator;

namespace eventgo_platform.Shared.Infrastructure.Mediator.Extensions;

public static class MediatorExtensions
{
    public static IServiceCollection AddDomainEventDispatcher(this IServiceCollection services)
    {
        services.AddSingleton<IDomainEventDispatcher, DomainEventDispatcher>();
        return services;
    }
}