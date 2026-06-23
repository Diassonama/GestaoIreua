using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/HistoricoNotificaco")]
public sealed class HistoricoNotificacoController : LegacyCrudController<HistoricoNotificaco>
{
    private readonly IMediator _mediator;

    public HistoricoNotificacoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] HistoricoNotificaco entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarHistoricoNotificacaoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new HistoricoNotificaco(dto.ComunidadeId, dto.Meio, dto.Destinatario, dto.Mensagem, dto.StatusEnvio, dto.Assunto);
            var created = await _mediator.Send(new CreateCommand<HistoricoNotificaco>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
