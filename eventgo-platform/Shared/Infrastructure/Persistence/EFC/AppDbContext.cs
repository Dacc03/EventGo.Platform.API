using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using eventgo_platform.Shared.Application.Interfaces;
using eventgo_platform.Shared.Domain.Model.Entities;
using eventgo_platform.Shared.Domain.Model.Events;
using eventgo_platform.Shared.Infrastructure.Mediator;
using eventgo_platform.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using Microsoft.EntityFrameworkCore;

namespace eventgo_platform.Shared.Infrastructure.Persistence.EFC;

public class AppDbContext : DbContext
{
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly IClock _clock;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        IDomainEventDispatcher dispatcher,
        IClock clock) : base(options)
    {
        _dispatcher = dispatcher;
        _clock = clock;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        var domainEvents = CollectDomainEvents();
        var result = await base.SaveChangesAsync(cancellationToken);
        await _dispatcher.DispatchAsync(domainEvents, cancellationToken);
        return result;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.ApplySharedConventions();
    }

    private void ApplyAuditInformation()
    {
        var utcNow = _clock.UtcNow;
        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.SetCreatedAt(utcNow);
                entry.Entity.SetUpdatedAt(utcNow);
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.SetUpdatedAt(utcNow);
            }
        }
    }

    private IReadOnlyCollection<IDomainEvent> CollectDomainEvents()
    {
        var domainEntities = ChangeTracker
            .Entries<IHasDomainEvents>()
            .Where(entry => entry.Entity.DomainEvents.Any())
            .ToList();

        var events = domainEntities
            .SelectMany(entry => entry.Entity.DomainEvents)
            .ToList();

        foreach (var entityEntry in domainEntities)
        {
            entityEntry.Entity.ClearDomainEvents();
        }

        return events;
    }
}
