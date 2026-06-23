using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Municipio")]
public sealed class MunicipioController : LegacyCrudController<Municipio>
{
    private readonly IMediator _mediator;

    public MunicipioController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Municipio entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarMunicipioDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new Municipio(dto.ProvinciaId, dto.Nome);
            var created = await _mediator.Send(new CreateCommand<Municipio>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
