using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed record UpdateCommand<TEntity>(TEntity Entity) : IRequest<bool>
    where TEntity : class;
