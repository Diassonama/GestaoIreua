using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/AssinantesDocumento")]
public sealed class AssinantesDocumentoController : LegacyCrudController<AssinantesDocumento>
{
    private readonly IMediator _mediator;

    public AssinantesDocumentoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] AssinantesDocumento entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarAssinanteDocumentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new AssinantesDocumento(dto.Nome, dto.Cargo, dto.TituloEclesiastico);
            var created = await _mediator.Send(new CreateCommand<AssinantesDocumento>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
