using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Patrimonio")]
public sealed class PatrimonioController : LegacyCrudController<Patrimonio>
{
    private readonly IMediator _mediator;

    public PatrimonioController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Patrimonio entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarPatrimonioDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new Patrimonio(dto.ComunidadeId, dto.ModeloId, dto.NumeroEtiqueta, dto.EstadoConservacao, dto.NumeroSerie, dto.ValorAquisicao, dto.DataAquisicao, dto.Observacoes, dto.FotoUrl);
            var created = await _mediator.Send(new CreateCommand<Patrimonio>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
