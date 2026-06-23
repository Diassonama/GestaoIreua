using MediatR;

namespace IREUA.Application.Common.CRUD;

public sealed record GetAllQuery<TEntity> : IRequest<IReadOnlyList<TEntity>>
    where TEntity : class;
