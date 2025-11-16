using eventgo_platform.Shared.Domain.Model.Entities;
using eventgo_platform.Shared.Infrastructure.Mediator;
using Microsoft.EntityFrameworkCore;

namespace eventgo_platform.Shared.Infrastructure.Persistence.EFC;

public class AppDbContext : DbContext
{
    private readonly IDomainEventDispatcher _dispatcher;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        IDomainEventDispatcher dispatcher
    ) : base(options)
    {
        _dispatcher = dispatcher;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = ChangeTracker
            .Entries<BaseEntity<Guid>>()   
            .SelectMany(e => e.Entity.DomainEvents)
            .ToList();
        var result = await base.SaveChangesAsync(cancellationToken);

        // Despacha eventos DESPUÉS del commit
        await _dispatcher.DispatchAsync(domainEvents, cancellationToken);

        return result;
    }
}