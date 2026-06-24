using IREUA.Application.Common.CRUD;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[ApiController]
public abstract class LegacyCrudController<TEntity> : ControllerBase
    where TEntity : class
{
    private readonly IMediator _mediator;

    protected LegacyCrudController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public virtual async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllQuery<TEntity>(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public virtual async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        var key = ConvertKey(id);
        var result = await _mediator.Send(new GetByIdQuery<TEntity>(key), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public virtual async Task<IActionResult> Create([FromBody] TEntity entity, CancellationToken cancellationToken)
    {
        var created = await _mediator.Send(new CreateCommand<TEntity>(entity), cancellationToken);
        return Ok(created);
    }

    [HttpPut]
    public virtual async Task<IActionResult> Update([FromBody] TEntity entity, CancellationToken cancellationToken)
    {
        var updated = await _mediator.Send(new UpdateCommand<TEntity>(entity), cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var key = ConvertKey(id);
        var deleted = await _mediator.Send(new DeleteCommand<TEntity>(key), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    protected virtual object ConvertKey(string id)
    {
        return int.TryParse(id, out var intId) ? intId : id;
    }
}
