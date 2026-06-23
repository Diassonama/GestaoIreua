using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed record CreateCommand<TEntity>(TEntity Entity) : IRequest<TEntity>
    where TEntity : class;
