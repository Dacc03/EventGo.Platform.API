using eventgo_platform.Shared.Domain.Model.Entities;
using eventgo_platform.Shared.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace eventgo_platform.Shared.Infrastructure.Persistence.EFC.Repositories;

public abstract class BaseRepository<T, TId> : IRepository<T, TId>
    where T : BaseEntity<TId>
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    protected BaseRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(TId id)
        => await _dbSet.FindAsync(id);

    public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);

    public void Update(T entity)
        => _dbSet.Update(entity);

    public void Remove(T entity)
        => _dbSet.Remove(entity);
}