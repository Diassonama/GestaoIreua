using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/FormasPagamento")]
public sealed class FormasPagamentoController : LegacyCrudController<FormasPagamento>
{
    private readonly IMediator _mediator;

    public FormasPagamentoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] FormasPagamento entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarFormaPagamentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new FormasPagamento(dto.Codigo, dto.Nome);
            var created = await _mediator.Send(new CreateCommand<FormasPagamento>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
