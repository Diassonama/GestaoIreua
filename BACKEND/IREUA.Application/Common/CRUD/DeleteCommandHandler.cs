using IREUA.Application.Abstractions.Persistence;
using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed class DeleteCommandHandler<TEntity> : IRequestHandler<DeleteCommand<TEntity>, bool>
    where TEntity : class
{
    private readonly ILegacyUnitOfWork _unitOfWork;

    public DeleteCommandHandler(ILegacyUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteCommand<TEntity> request, CancellationToken cancellationToken)
    {
        var deleted = await _unitOfWork.DeleteAsync<TEntity>(request.Id, cancellationToken);
        if (!deleted)
        {
            return false;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
