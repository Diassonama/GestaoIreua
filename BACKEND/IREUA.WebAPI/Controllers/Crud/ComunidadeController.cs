using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Application.Abstractions.Persistence;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using IREUA.WebAPI.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Comunidade")]
public sealed class ComunidadeController : LegacyCrudController<Comunidade>
{
    private readonly IMediator _mediator;
    private readonly IComunidadeService _comunidadeService;
    private readonly IREUADbContext _dbContext;

    public ComunidadeController(
        IMediator mediator,
        IComunidadeService comunidadeService,
        IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _comunidadeService = comunidadeService;
        _dbContext = dbContext;
    }

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var scope = User.GetTenantScope();
        var query = _dbContext.Comunidades
            .AsNoTracking()
            .Where(item => !scope.RestritoEstrutura && (!scope.ComunidadeId.HasValue || item.Id == scope.ComunidadeId.Value));

        var comunidades = await query
            .OrderBy(item => item.Nome)
            .Select(item => new ComunidadeListaDto(
                item.Id,
                item.Nome,
                item.CodigoComunidade,
                item.Bairro,
                item.MunicipioId,
                item.Municipio.Municipio1,
                item.Municipio.ProvinciaId,
                item.Municipio.Provincia.Provincia1,
                item.Rua,
                item.NomeLider,
                item.NumeroEstimadoFieis,
                item.NumeroHomens,
                item.NumeroMulheres,
                item.NumeroJovens,
                item.NumeroCriancas,
                item.ResponsavelProvincial,
                item.ResponsavelMunicipal,
                item.IsActivo,
                item.DataCriacao))
            .ToListAsync(cancellationToken);

        return Ok(comunidades);
    }

    [HttpGet("selecionar")]
    public async Task<IActionResult> Selecionar(CancellationToken cancellationToken)
    {
        var scope = User.GetTenantScope();
        var query = _dbContext.Comunidades
            .AsNoTracking()
            .Where(item => item.IsActivo && !scope.RestritoEstrutura && (!scope.ComunidadeId.HasValue || item.Id == scope.ComunidadeId.Value));

        var comunidades = await query
            .OrderBy(item => item.Nome)
            .Select(item => new OpcaoSelecaoDto(item.Id, item.Nome, null))
            .ToListAsync(cancellationToken);

        return Ok(comunidades);
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(id, out var comunidadeId))
        {
            return BadRequest(new { mensagem = "Identificador inválido." });
        }

        var scope = User.GetTenantScope();
        if (scope.RestritoEstrutura || (scope.ComunidadeId.HasValue && comunidadeId != scope.ComunidadeId.Value))
        {
            return NotFound();
        }

        var comunidade = await _dbContext.Comunidades
            .AsNoTracking()
            .Where(item => item.Id == comunidadeId)
            .Select(item => new ComunidadeListaDto(
                item.Id,
                item.Nome,
                item.CodigoComunidade,
                item.Bairro,
                item.MunicipioId,
                item.Municipio.Municipio1,
                item.Municipio.ProvinciaId,
                item.Municipio.Provincia.Provincia1,
                item.Rua,
                item.NomeLider,
                item.NumeroEstimadoFieis,
                item.NumeroHomens,
                item.NumeroMulheres,
                item.NumeroJovens,
                item.NumeroCriancas,
                item.ResponsavelProvincial,
                item.ResponsavelMunicipal,
                item.IsActivo,
                item.DataCriacao))
            .SingleOrDefaultAsync(cancellationToken);

        return comunidade is null ? NotFound() : Ok(comunidade);
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Comunidade entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarComunidadeDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var scope = User.GetTenantScope();
            if (!scope.SemRestricao)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para cadastrar comunidades neste escopo." });
            }

            var comunidade = await _comunidadeService.CriarComunidadeAsync(dto, cancellationToken);
            return Ok(comunidade);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("atualizar/{id:int}")]
    public async Task<IActionResult> Atualizar(
        [FromRoute] int id,
        [FromBody] CriarComunidadeDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var scope = User.GetTenantScope();
            if (scope.RestritoEstrutura || (scope.ComunidadeId.HasValue && id != scope.ComunidadeId.Value))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para atualizar esta comunidade." });
            }

            var comunidade = await _comunidadeService.AtualizarComunidadeAsync(id, dto, cancellationToken);
            return comunidade is null ? NotFound() : Ok(comunidade);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}

public sealed record ComunidadeListaDto(
    int Id,
    string Nome,
    string? CodigoComunidade,
    string Bairro,
    int MunicipioId,
    string? MunicipioNome,
    int ProvinciaId,
    string? ProvinciaNome,
    string? Rua,
    string? NomeLider,
    int? NumeroEstimadoFieis,
    int? NumeroHomens,
    int? NumeroMulheres,
    int? NumeroJovens,
    int? NumeroCriancas,
    string? ResponsavelProvincial,
    string? ResponsavelMunicipal,
    bool IsActivo,
    DateTime DataCriacao);

public sealed record OpcaoSelecaoDto(int Id, string Label, int? ParentId);
