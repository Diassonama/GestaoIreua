using IREUA.Application.Abstractions.Persistence;
using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed class GetAllQueryHandler<TEntity> : IRequestHandler<GetAllQuery<TEntity>, IReadOnlyList<TEntity>>
    where TEntity : class
{
    private readonly IEntityReadRepository<TEntity> _entityReadRepository;

    public GetAllQueryHandler(IEntityReadRepository<TEntity> entityReadRepository)
    {
        _entityReadRepository = entityReadRepository;
    }

    public async Task<IReadOnlyList<TEntity>> Handle(GetAllQuery<TEntity> request, CancellationToken cancellationToken)
    {
        var data = await _entityReadRepository.GetAllIncludingRelationsAsync(cancellationToken);
        return data;
    }
}
