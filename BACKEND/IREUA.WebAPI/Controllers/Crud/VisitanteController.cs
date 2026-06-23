using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Visitante")]
public sealed class VisitanteController : LegacyCrudController<Visitante>
{
    private readonly IMediator _mediator;

    public VisitanteController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Visitante entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarVisitanteDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new Visitante(
                dto.ComunidadeId,
                dto.NomeCompleto,
                dto.DataVisita,
                dto.EstadoIntegracao,
                dto.Telefone,
                dto.Email,
                dto.Endereco,
                dto.ConvidadoPor,
                dto.PedidoOracao);

            var created = await _mediator.Send(new CreateCommand<Visitante>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
