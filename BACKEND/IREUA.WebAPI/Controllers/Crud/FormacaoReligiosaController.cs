using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/FormacaoReligiosa")]
public sealed class FormacaoReligiosaController : LegacyCrudController<FormacaoReligiosa>
{
    private readonly IMediator _mediator;

    public FormacaoReligiosaController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] FormacaoReligiosa entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarFormacaoReligiosaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new FormacaoReligiosa(dto.Nome, dto.Descricao);
            var created = await _mediator.Send(new CreateCommand<FormacaoReligiosa>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
