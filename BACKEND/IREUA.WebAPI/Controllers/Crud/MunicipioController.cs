using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Municipio")]
public sealed class MunicipioController : LegacyCrudController<Municipio>
{
    private readonly IMediator _mediator;
    private readonly IREUADbContext _dbContext;

    public MunicipioController(IMediator mediator, IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Municipio entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var municipios = await _dbContext.Municipios
            .AsNoTracking()
            .Where(item => item.Id > 0)
            .OrderBy(item => item.Municipio1)
            .Select(item => new MunicipioListaDto(
                item.Id,
                item.ProvinciaId,
                item.Provincia.Provincia1,
                item.Municipio1,
                item.Status))
            .ToListAsync(cancellationToken);

        return Ok(municipios);
    }

    [HttpGet("selecionar")]
    public async Task<IActionResult> Selecionar(CancellationToken cancellationToken)
    {
        var municipios = await _dbContext.Municipios
            .AsNoTracking()
            .Where(item => item.Id > 0 && item.Status != 0)
            .OrderBy(item => item.Municipio1)
            .Select(item => new MunicipioSelecaoDto(item.Id, item.ProvinciaId, item.Municipio1))
            .ToListAsync(cancellationToken);

        return Ok(municipios);
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarMunicipioDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var nextId = await _dbContext.Municipios
                .AsNoTracking()
                .MaxAsync(item => (int?)item.Id, cancellationToken) ?? 0;
            var entity = new Municipio(nextId + 1, dto.ProvinciaId, dto.Nome);
            var created = await _mediator.Send(new CreateCommand<Municipio>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}

public sealed record MunicipioListaDto(int Id, int ProvinciaId, string? ProvinciaNome, string? Municipio1, int? Status);
public sealed record MunicipioSelecaoDto(int Id, int ProvinciaId, string? Municipio1);
