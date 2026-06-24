using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/TemplatesDocumento")]
public sealed class TemplatesDocumentoController : LegacyCrudController<TemplatesDocumento>
    {
        private readonly IMediator _mediator;
        private readonly IREUADbContext _dbContext;

    public TemplatesDocumentoController(IMediator mediator, IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] TemplatesDocumento entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var templates = await _dbContext.TemplatesDocumentos
            .AsNoTracking()
            .OrderBy(item => item.Nome)
            .Select(item => new TemplateDocumentoListaDto(
                item.Id,
                item.Nome,
                item.CabecalhoTemplate,
                item.ClausulaGarantiaTemplate,
                item.ClausulaEncerramentoTemplate,
                item.DataAtualizacao))
            .ToListAsync(cancellationToken);

        return Ok(templates);
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(id, out var templateId))
        {
            return BadRequest(new { mensagem = "Identificador inválido." });
        }

        var template = await _dbContext.TemplatesDocumentos
            .AsNoTracking()
            .Where(item => item.Id == templateId)
            .Select(item => new TemplateDocumentoListaDto(
                item.Id,
                item.Nome,
                item.CabecalhoTemplate,
                item.ClausulaGarantiaTemplate,
                item.ClausulaEncerramentoTemplate,
                item.DataAtualizacao))
            .SingleOrDefaultAsync(cancellationToken);

        return template is null ? NotFound() : Ok(template);
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarTemplateDocumentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new TemplatesDocumento(
                dto.Nome,
                dto.CabecalhoTemplate,
                dto.ClausulaGarantiaTemplate,
                dto.ClausulaEncerramentoTemplate);

            var created = await _mediator.Send(new CreateCommand<TemplatesDocumento>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    public sealed record TemplateDocumentoListaDto(
        int Id,
        string Nome,
        string CabecalhoTemplate,
        string ClausulaGarantiaTemplate,
        string ClausulaEncerramentoTemplate,
        DateTime DataAtualizacao);
}
