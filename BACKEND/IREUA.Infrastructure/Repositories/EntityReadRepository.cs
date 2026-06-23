using IREUA.Application.Abstractions.Persistence;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace IREUA.Infrastructure.Repositories;

public sealed class EntityReadRepository<TEntity> : IEntityReadRepository<TEntity>
    where TEntity : class
{
    private readonly IREUADbContext _dbContext;

    public EntityReadRepository(IREUADbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<TEntity>> GetAllIncludingRelationsAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbContext.Set<TEntity>().AsNoTracking();

        var entityType = _dbContext.Model.FindEntityType(typeof(TEntity));
        if (entityType is null)
        {
            return await query.ToListAsync(cancellationToken);
        }

        foreach (var includePath in GetIncludePaths(entityType, maxDepth: 2))
        {
            query = query.Include(includePath);
        }

        return await query.ToListAsync(cancellationToken);
    }

    private static IEnumerable<string> GetIncludePaths(IEntityType rootEntityType, int maxDepth)
    {
        var includePaths = new HashSet<string>(StringComparer.Ordinal);

        foreach (var navigation in rootEntityType.GetNavigations())
        {
            CollectPaths(navigation, navigation.Name, maxDepth, includePaths);
        }

        return includePaths;
    }

    private static void CollectPaths(INavigation navigation, string currentPath, int remainingDepth, ISet<string> includePaths)
    {
        if (!includePaths.Add(currentPath))
        {
            return;
        }

        if (remainingDepth <= 1)
        {
            return;
        }

        foreach (var childNavigation in navigation.TargetEntityType.GetNavigations())
        {
            // Prevent immediate back-reference loops (A -> B -> A)
            if (childNavigation.TargetEntityType.ClrType == navigation.DeclaringEntityType.ClrType)
            {
                continue;
            }

            CollectPaths(childNavigation, $"{currentPath}.{childNavigation.Name}", remainingDepth - 1, includePaths);
        }
    }
}
