using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/PrecosDocumento")]
public sealed class PrecosDocumentoController : LegacyCrudController<PrecosDocumento>
{
    private readonly IMediator _mediator;
    private readonly IREUADbContext _dbContext;

    public PrecosDocumentoController(IMediator mediator, IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] PrecosDocumento entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarPrecoDocumentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var existente = await _dbContext.PrecosDocumentos
                .FirstOrDefaultAsync(item => item.TemplateId == dto.TemplateId, cancellationToken);
            if (existente is not null)
            {
                existente.AtualizarValor(dto.ValorEmissao);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return Ok(existente);
            }

            var entity = new PrecosDocumento(dto.TemplateId, dto.ValorEmissao);
            var created = await _mediator.Send(new CreateCommand<PrecosDocumento>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("template/{templateId:int}")]
    public async Task<IActionResult> ObterPorTemplate(
        [FromRoute] int templateId,
        CancellationToken cancellationToken)
    {
        var preco = await _dbContext.PrecosDocumentos
            .AsNoTracking()
            .Where(item => item.TemplateId == templateId)
            .Select(item => new { item.TemplateId, item.ValorEmissao, item.DataAtualizacao })
            .FirstOrDefaultAsync(cancellationToken);

        return preco is null ? NotFound(new { mensagem = "Preço não configurado para este template." }) : Ok(preco);
    }
}
