using IREUA.Application.Abstractions.Persistence;
using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed class UpdateCommandHandler<TEntity> : IRequestHandler<UpdateCommand<TEntity>, bool>
    where TEntity : class
{
    private readonly ILegacyUnitOfWork _unitOfWork;

    public UpdateCommandHandler(ILegacyUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateCommand<TEntity> request, CancellationToken cancellationToken)
    {
        var updated = await _unitOfWork.UpdateAsync(request.Entity, cancellationToken);
        if (!updated)
        {
            return false;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
