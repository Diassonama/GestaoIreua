using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/SeriesDocumento")]
public sealed class SeriesDocumentoController : LegacyCrudController<SeriesDocumento>
{
    private readonly IMediator _mediator;

    public SeriesDocumentoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] SeriesDocumento entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarSerieDocumentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new SeriesDocumento(dto.TemplateId, dto.SiglaDoc, dto.Serie, dto.Ano, dto.Numerador);
            var created = await _mediator.Send(new CreateCommand<SeriesDocumento>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
