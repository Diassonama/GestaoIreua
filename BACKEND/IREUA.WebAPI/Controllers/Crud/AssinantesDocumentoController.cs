using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/AssinantesDocumento")]
public sealed class AssinantesDocumentoController : LegacyCrudController<AssinantesDocumento>
{
    private readonly IMediator _mediator;
    private readonly IREUADbContext _dbContext;

    public AssinantesDocumentoController(IMediator mediator, IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] AssinantesDocumento entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var assinantes = await _dbContext.AssinantesDocumentos
            .AsNoTracking()
            .OrderBy(item => item.Nome)
            .Select(item => new AssinanteDocumentoListaDto(
                item.Id,
                item.Nome,
                item.Cargo,
                item.TituloEclesiastico,
                item.IsActive,
                item.DataCadastro))
            .ToListAsync(cancellationToken);

        return Ok(assinantes);
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(id, out var assinanteId))
        {
            return BadRequest(new { mensagem = "Identificador inválido." });
        }

        var assinante = await _dbContext.AssinantesDocumentos
            .AsNoTracking()
            .Where(item => item.Id == assinanteId)
            .Select(item => new AssinanteDocumentoListaDto(
                item.Id,
                item.Nome,
                item.Cargo,
                item.TituloEclesiastico,
                item.IsActive,
                item.DataCadastro))
            .SingleOrDefaultAsync(cancellationToken);

        return assinante is null ? NotFound() : Ok(assinante);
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

    public sealed record AssinanteDocumentoListaDto(
        int Id,
        string Nome,
        string Cargo,
        string? TituloEclesiastico,
        bool IsActive,
        DateTime DataCadastro);
}
