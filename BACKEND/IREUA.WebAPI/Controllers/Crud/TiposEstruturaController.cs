using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/TiposEstrutura")]
public sealed class TiposEstruturaController : LegacyCrudController<TiposEstrutura>
{
    private readonly IMediator _mediator;

    public TiposEstruturaController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] TiposEstrutura entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarTipoEstruturaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new TiposEstrutura(dto.Nome, dto.Prefixo);
            var created = await _mediator.Send(new CreateCommand<TiposEstrutura>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
