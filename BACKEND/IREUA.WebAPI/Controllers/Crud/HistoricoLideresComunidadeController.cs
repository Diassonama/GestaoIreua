using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/HistoricoLideresComunidade")]
public sealed class HistoricoLideresComunidadeController : LegacyCrudController<HistoricoLideresComunidade>
{
    private readonly IMediator _mediator;

    public HistoricoLideresComunidadeController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] HistoricoLideresComunidade entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarHistoricoLiderComunidadeDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new HistoricoLideresComunidade(dto.ComunidadeId, dto.PessoaId, dto.DataInicio, dto.DataFim, dto.MotivoAlteracao, dto.Observacoes);
            var created = await _mediator.Send(new CreateCommand<HistoricoLideresComunidade>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
