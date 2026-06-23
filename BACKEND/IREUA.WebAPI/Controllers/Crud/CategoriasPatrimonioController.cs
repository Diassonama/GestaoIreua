using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/CategoriasPatrimonio")]
public sealed class CategoriasPatrimonioController : LegacyCrudController<CategoriasPatrimonio>
{
    private readonly IMediator _mediator;

    public CategoriasPatrimonioController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] CategoriasPatrimonio entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarCategoriaPatrimonioDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new CategoriasPatrimonio(dto.Nome);
            var created = await _mediator.Send(new CreateCommand<CategoriasPatrimonio>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
