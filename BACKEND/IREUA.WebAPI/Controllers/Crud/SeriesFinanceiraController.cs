using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/SeriesFinanceira")]
public sealed class SeriesFinanceiraController : LegacyCrudController<SeriesFinanceira>
{
    private readonly IMediator _mediator;

    public SeriesFinanceiraController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] SeriesFinanceira entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarSerieFinanceiraDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new SeriesFinanceira(dto.TipoDocumento, dto.Ano, dto.UltimoNumero);
            var created = await _mediator.Send(new CreateCommand<SeriesFinanceira>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
