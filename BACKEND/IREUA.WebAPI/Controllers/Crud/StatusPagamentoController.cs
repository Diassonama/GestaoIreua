using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/StatusPagamento")]
public sealed class StatusPagamentoController : LegacyCrudController<StatusPagamento>
{
    private readonly IMediator _mediator;

    public StatusPagamentoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] StatusPagamento entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarStatusPagamentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new StatusPagamento(dto.Codigo, dto.Nome, dto.Descricao, dto.CorHexadecimal);
            var created = await _mediator.Send(new CreateCommand<StatusPagamento>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
