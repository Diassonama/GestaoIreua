using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/ModelosEquipamento")]
public sealed class ModelosEquipamentoController : LegacyCrudController<ModelosEquipamento>
{
    private readonly IMediator _mediator;

    public ModelosEquipamentoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] ModelosEquipamento entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarModeloEquipamentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new ModelosEquipamento(dto.CategoriaId, dto.Marca, dto.NomeModelo, dto.EspecificacoesTecnicas);
            var created = await _mediator.Send(new CreateCommand<ModelosEquipamento>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
