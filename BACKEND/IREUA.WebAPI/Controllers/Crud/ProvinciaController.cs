using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Provincia")]
public sealed class ProvinciaController : LegacyCrudController<Provincia>
{
    private readonly IMediator _mediator;
    private readonly IREUADbContext _dbContext;

    public ProvinciaController(IMediator mediator, IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Provincia entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpGet("selecionar")]
    public async Task<IActionResult> Selecionar(CancellationToken cancellationToken)
    {
        var provincias = await _dbContext.Provincias
            .AsNoTracking()
            .Where(item => item.Id > 0 && item.Status != 0)
            .OrderBy(item => item.Provincia1)
            .Select(item => new ProvinciaSelecaoDto(item.Id, item.Provincia1, item.Status))
            .ToListAsync(cancellationToken);

        return Ok(provincias);
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarProvinciaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new Provincia(dto.RegiaoId, dto.Nome);
            var created = await _mediator.Send(new CreateCommand<Provincia>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}

public sealed record ProvinciaSelecaoDto(int Id, string? Provincia1, int? Status);
