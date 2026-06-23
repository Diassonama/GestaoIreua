using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/EstadosCivi")]
public sealed class EstadosCiviController : LegacyCrudController<EstadosCivi>
{
    private readonly IMediator _mediator;

    public EstadosCiviController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] EstadosCivi entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarEstadoCivilDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new EstadosCivi(dto.Nome);
            var created = await _mediator.Send(new CreateCommand<EstadosCivi>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
