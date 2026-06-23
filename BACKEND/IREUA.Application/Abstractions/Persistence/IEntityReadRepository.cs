namespace IREUA.Application.Abstractions.Persistence;

public interface IEntityReadRepository<TEntity>
    where TEntity : class
{
    Task<List<TEntity>> GetAllIncludingRelationsAsync(CancellationToken cancellationToken = default);
}
