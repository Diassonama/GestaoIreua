using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/TiposTransacao")]
public sealed class TiposTransacaoController : LegacyCrudController<TiposTransacao>
{
    private readonly IMediator _mediator;

    public TiposTransacaoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] TiposTransacao entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarTipoTransacaoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new TiposTransacao(dto.Codigo, dto.Nome, dto.Categoria);
            var created = await _mediator.Send(new CreateCommand<TiposTransacao>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
