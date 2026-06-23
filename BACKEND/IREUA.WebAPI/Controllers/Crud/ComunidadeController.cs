using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Application.Abstractions.Persistence;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Comunidade")]
public sealed class ComunidadeController : LegacyCrudController<Comunidade>
{
    private readonly IMediator _mediator;
    private readonly IComunidadeService _comunidadeService;

    public ComunidadeController(IMediator mediator, IComunidadeService comunidadeService) : base(mediator)
    {
        _mediator = mediator;
        _comunidadeService = comunidadeService;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Comunidade entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarComunidadeDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var comunidade = await _comunidadeService.CriarComunidadeAsync(dto, cancellationToken);
            return Ok(comunidade);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("atualizar/{id:int}")]
    public async Task<IActionResult> Atualizar(
        [FromRoute] int id,
        [FromBody] CriarComunidadeDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var comunidade = await _comunidadeService.AtualizarComunidadeAsync(id, dto, cancellationToken);
            return comunidade is null ? NotFound() : Ok(comunidade);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
