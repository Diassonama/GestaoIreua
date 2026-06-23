using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/TiposDocumentosAnexo")]
public sealed class TiposDocumentosAnexoController : LegacyCrudController<TiposDocumentosAnexo>
{
    private readonly IMediator _mediator;

    public TiposDocumentosAnexoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] TiposDocumentosAnexo entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarTipoDocumentoAnexoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new TiposDocumentosAnexo(dto.Codigo, dto.Nome, dto.IsObrigatorio);
            var created = await _mediator.Send(new CreateCommand<TiposDocumentosAnexo>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
