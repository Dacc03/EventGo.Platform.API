using eventgo_platform.Shared.Domain.Model.Entities;

namespace eventgo_platform.Shared.Domain.Repositories;

public interface IRepository<T, TId> where T : BaseEntity<TId>
{
    Task<T?> GetByIdAsync(TId id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}