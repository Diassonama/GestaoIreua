using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/AgendaEvento")]
public sealed class AgendaEventoController : LegacyCrudController<AgendaEvento>
{
    private readonly IMediator _mediator;

    public AgendaEventoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] AgendaEvento entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarAgendaEventoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new AgendaEvento(dto.Titulo, dto.Descricao, dto.DataInicio, dto.DataTermino, dto.Localizacao, dto.TipoEvento, dto.ComunidadeId);
            var created = await _mediator.Send(new CreateCommand<AgendaEvento>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
