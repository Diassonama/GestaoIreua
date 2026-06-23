using IREUA.Application.Abstractions.Persistence;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Persistence.UnitOfWork;

public sealed class LegacyUnitOfWork : ILegacyUnitOfWork
{
    private readonly IREUADbContext _dbContext;

    public LegacyUnitOfWork(IREUADbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<TEntity>> GetAllAsync<TEntity>(CancellationToken cancellationToken = default)
        where TEntity : class
    {
        return _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<TEntity?> GetByIdAsync<TEntity>(object id, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        return _dbContext.Set<TEntity>().FindAsync([id], cancellationToken).AsTask();
    }

    public async Task<TEntity> AddAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        await _dbContext.Set<TEntity>().AddAsync(entity, cancellationToken);
        return entity;
    }

    public Task<bool> UpdateAsync<TEntity>(TEntity entity, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        _dbContext.Set<TEntity>().Update(entity);
        return Task.FromResult(true);
    }

    public async Task<bool> DeleteAsync<TEntity>(object id, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        var entity = await _dbContext.Set<TEntity>().FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _dbContext.Set<TEntity>().Remove(entity);
        return true;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
