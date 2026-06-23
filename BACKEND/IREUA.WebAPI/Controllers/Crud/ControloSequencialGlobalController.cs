using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/ControloSequencialGlobal")]
public sealed class ControloSequencialGlobalController : LegacyCrudController<ControloSequencialGlobal>
{
    private readonly IMediator _mediator;

    public ControloSequencialGlobalController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] ControloSequencialGlobal entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarControloSequencialGlobalDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new ControloSequencialGlobal(dto.Chave, dto.UltimoNumero);
            var created = await _mediator.Send(new CreateCommand<ControloSequencialGlobal>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
