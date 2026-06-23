using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed record DeleteCommand<TEntity>(object Id) : IRequest<bool>
    where TEntity : class;
