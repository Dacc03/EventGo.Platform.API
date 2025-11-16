using System.Linq.Expressions;

namespace eventgo_platform.Shared.Domain.Repositories;

public interface ISpecification<T>
{
    Expression<Func<T, bool>>? Criteria { get; }

    List<Expression<Func<T, object>>> Includes { get; }
}