using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/FormacaoAcademica")]
public sealed class FormacaoAcademicaController : LegacyCrudController<FormacaoAcademica>
{
    private readonly IMediator _mediator;

    public FormacaoAcademicaController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] FormacaoAcademica entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarFormacaoAcademicaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new FormacaoAcademica(dto.Nome, dto.Descricao);
            var created = await _mediator.Send(new CreateCommand<FormacaoAcademica>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
