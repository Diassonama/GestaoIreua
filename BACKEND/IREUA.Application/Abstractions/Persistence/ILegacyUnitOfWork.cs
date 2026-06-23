using System.Linq.Expressions;

namespace IREUA.Application.Abstractions.Persistence;

public interface ILegacyUnitOfWork
{
    Task<List<TEntity>> GetAllAsync<TEntity>(CancellationToken cancellationToken = default)
        where TEntity : class;

    Task<TEntity?> GetByIdAsync<TEntity>(object id, CancellationToken cancellationToken = default)
        where TEntity : class;

    Task<TEntity> AddAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default)
        where TEntity : class;

    Task<bool> UpdateAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default)
        where TEntity : class;

    Task<bool> DeleteAsync<TEntity>(object id, CancellationToken cancellationToken = default)
        where TEntity : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
