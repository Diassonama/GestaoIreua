using IREUA.Application.Abstractions.Persistence;
using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed class CreateCommandHandler<TEntity> : IRequestHandler<CreateCommand<TEntity>, TEntity>
    where TEntity : class
{
    private readonly ILegacyUnitOfWork _unitOfWork;

    public CreateCommandHandler(ILegacyUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TEntity> Handle(CreateCommand<TEntity> request, CancellationToken cancellationToken)
    {
        var created = await _unitOfWork.AddAsync(request.Entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return created;
    }
}
