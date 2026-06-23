using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/TransacoesFinanceira")]
public sealed class TransacoesFinanceiraController : LegacyCrudController<TransacoesFinanceira>
{
    private readonly IMediator _mediator;

    public TransacoesFinanceiraController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] TransacoesFinanceira entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarTransacaoFinanceiraDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new TransacoesFinanceira(
                dto.ComunidadeId,
                dto.Valor,
                dto.Descricao,
                dto.UtilizadorId,
                dto.TipoTransacaoId,
                dto.FormaPagamentoId,
                dto.DocumentoEmitidoId,
                dto.CotaMensalId);

            var created = await _mediator.Send(new CreateCommand<TransacoesFinanceira>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
