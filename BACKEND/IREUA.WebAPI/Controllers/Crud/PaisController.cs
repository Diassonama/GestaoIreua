using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Pais")]
public sealed class PaisController : LegacyCrudController<Pais>
{
    private readonly IREUADbContext _dbContext;

    public PaisController(IMediator mediator, IREUADbContext dbContext) : base(mediator)
    {
        _dbContext = dbContext;
    }

    [HttpGet("selecionar")]
    public async Task<IActionResult> Selecionar(CancellationToken cancellationToken)
    {
        var paises = await _dbContext.Paises
            .AsNoTracking()
            .OrderBy(item => item.PaisNome)
            .Select(item => new PaisSelecaoDto(
                item.IdPais,
                item.PaisNome,
                item.Nacionalidade,
                item.Sigla))
            .ToListAsync(cancellationToken);

        return Ok(paises);
    }
}

public sealed record PaisSelecaoDto(
    int Id,
    string? Pais,
    string? Nacionalidade,
    string? Sigla);
