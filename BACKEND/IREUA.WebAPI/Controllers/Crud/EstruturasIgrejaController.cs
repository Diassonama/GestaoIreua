using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Application.Abstractions.Persistence;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/EstruturasIgreja")]
public sealed class EstruturasIgrejaController : LegacyCrudController<EstruturasIgreja>
{
    private readonly IMediator _mediator;
    private readonly IEstruturaIgrejaService _estruturaIgrejaService;

    public EstruturasIgrejaController(IMediator mediator, IEstruturaIgrejaService estruturaIgrejaService) : base(mediator)
    {
        _mediator = mediator;
        _estruturaIgrejaService = estruturaIgrejaService;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] EstruturasIgreja entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarEstruturaIgrejaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var estrutura = await _estruturaIgrejaService.CriarEstruturaIgrejaAsync(dto, cancellationToken);
            return Ok(estrutura);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("atualizar/{id:int}")]
    public async Task<IActionResult> Atualizar(
        [FromRoute] int id,
        [FromBody] CriarEstruturaIgrejaDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var estrutura = await _estruturaIgrejaService.AtualizarEstruturaIgrejaAsync(id, dto, cancellationToken);
            return estrutura is null ? NotFound() : Ok(estrutura);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
