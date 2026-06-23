using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed record GetByIdQuery<TEntity>(object Id) : IRequest<TEntity?>
    where TEntity : class;
