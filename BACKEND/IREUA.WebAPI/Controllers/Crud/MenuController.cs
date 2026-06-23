using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Menu")]
public sealed class MenuController : LegacyCrudController<Menu>
{
    private readonly IMediator _mediator;

    public MenuController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Menu entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarMenuDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new Menu(dto.Title, dto.Order, dto.ParentId, dto.Icon, dto.Route);
            var created = await _mediator.Send(new CreateCommand<Menu>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
