using IREUA.Application.Abstractions.Persistence;
using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed class GetByIdQueryHandler<TEntity> : IRequestHandler<GetByIdQuery<TEntity>, TEntity?>
    where TEntity : class
{
    private readonly ILegacyUnitOfWork _unitOfWork;

    public GetByIdQueryHandler(ILegacyUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<TEntity?> Handle(GetByIdQuery<TEntity> request, CancellationToken cancellationToken)
    {
        return _unitOfWork.GetByIdAsync<TEntity>(request.Id, cancellationToken);
    }
}
