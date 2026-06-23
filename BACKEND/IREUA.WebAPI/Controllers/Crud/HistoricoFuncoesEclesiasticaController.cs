using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/HistoricoFuncoesEclesiastica")]
public sealed class HistoricoFuncoesEclesiasticaController : LegacyCrudController<HistoricoFuncoesEclesiastica>
{
    private readonly IMediator _mediator;

    public HistoricoFuncoesEclesiasticaController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] HistoricoFuncoesEclesiastica entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarHistoricoFuncaoEclesiasticaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new HistoricoFuncoesEclesiastica(dto.PessoaId, dto.FuncaoId, dto.DataNomeacao, dto.LocalNomeacao, dto.Oficiante, dto.Observacoes);
            var created = await _mediator.Send(new CreateCommand<HistoricoFuncoesEclesiastica>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
