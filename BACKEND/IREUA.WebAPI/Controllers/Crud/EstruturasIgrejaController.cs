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

[Route("api/EstruturasIgreja")]
public sealed class EstruturasIgrejaController : LegacyCrudController<EstruturasIgreja>
{
    private readonly IMediator _mediator;
    private readonly IEstruturaIgrejaService _estruturaIgrejaService;
    private readonly IREUADbContext _dbContext;

    public EstruturasIgrejaController(
        IMediator mediator,
        IEstruturaIgrejaService estruturaIgrejaService,
        IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _estruturaIgrejaService = estruturaIgrejaService;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] EstruturasIgreja entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var scope = User.GetTenantScope();
        var query = _dbContext.EstruturasIgrejas
            .AsNoTracking()
            .Where(item =>
                (!scope.ComunidadeId.HasValue || item.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || item.Id == scope.EstruturaIgrejaId.Value));

        var estruturas = await query
            .OrderBy(item => item.Nome)
            .Select(item => new EstruturaIgrejaListaDto(
                item.Id,
                item.ComunidadeId,
                item.TipoEstruturaId,
                item.Nome,
                item.Credencial,
                item.Bairro,
                item.Rua,
                item.MunicipioId,
                item.NomeLider,
                item.NumeroEstimadoFieis,
                item.NumeroHomens,
                item.NumeroMulheres,
                item.NumeroJovens,
                item.NumeroCriancas,
                item.ResponsavelProvincial,
                item.ResponsavelMunicipal,
                item.ResponsavelLocal,
                item.IsActive,
                item.DataCriacao))
            .ToListAsync(cancellationToken);

        return Ok(estruturas);
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(id, out var estruturaId))
        {
            return BadRequest(new { mensagem = "Identificador inválido." });
        }

        var scope = User.GetTenantScope();
        var estrutura = await _dbContext.EstruturasIgrejas
            .AsNoTracking()
            .Where(item =>
                item.Id == estruturaId
                && (!scope.ComunidadeId.HasValue || item.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || item.Id == scope.EstruturaIgrejaId.Value))
            .Select(item => new EstruturaIgrejaListaDto(
                item.Id,
                item.ComunidadeId,
                item.TipoEstruturaId,
                item.Nome,
                item.Credencial,
                item.Bairro,
                item.Rua,
                item.MunicipioId,
                item.NomeLider,
                item.NumeroEstimadoFieis,
                item.NumeroHomens,
                item.NumeroMulheres,
                item.NumeroJovens,
                item.NumeroCriancas,
                item.ResponsavelProvincial,
                item.ResponsavelMunicipal,
                item.ResponsavelLocal,
                item.IsActive,
                item.DataCriacao))
            .SingleOrDefaultAsync(cancellationToken);

        return estrutura is null ? NotFound() : Ok(estrutura);
    }

    [HttpGet("selecionar")]
    public async Task<IActionResult> Selecionar(CancellationToken cancellationToken)
    {
        var scope = User.GetTenantScope();
        var estruturas = await _dbContext.EstruturasIgrejas
            .AsNoTracking()
            .Where(item =>
                item.IsActive
                && (!scope.ComunidadeId.HasValue || item.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || item.Id == scope.EstruturaIgrejaId.Value))
            .OrderBy(item => item.Nome)
            .Select(item => new OpcaoSelecaoDto(item.Id, item.Nome, item.ComunidadeId))
            .ToListAsync(cancellationToken);

        return Ok(estruturas);
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarEstruturaIgrejaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var scope = User.GetTenantScope();
            if (scope.EstruturaIgrejaId.HasValue || (scope.ComunidadeId.HasValue && dto.ComunidadeId != scope.ComunidadeId.Value))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para cadastrar estruturas fora do seu escopo." });
            }

            var estrutura = await _estruturaIgrejaService.CriarEstruturaIgrejaAsync(dto, cancellationToken);
            return Ok(estrutura);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("atualizar/{id:int}")]
    public async Task<IActionResult> Atualizar(
        [FromRoute] int id,
        [FromBody] CriarEstruturaIgrejaDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var scope = User.GetTenantScope();
            if (scope.EstruturaIgrejaId.HasValue && id != scope.EstruturaIgrejaId.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para atualizar esta estrutura." });
            }

            if (scope.ComunidadeId.HasValue && dto.ComunidadeId != scope.ComunidadeId.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para mover a estrutura para outra comunidade." });
            }

            var estrutura = await _estruturaIgrejaService.AtualizarEstruturaIgrejaAsync(id, dto, cancellationToken);
            return estrutura is null ? NotFound() : Ok(estrutura);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    public sealed record EstruturaIgrejaListaDto(
        int Id,
        int ComunidadeId,
        int TipoEstruturaId,
        string Nome,
        string? Credencial,
        string Bairro,
        string? Rua,
        int MunicipioId,
        string? NomeLider,
        int? NumeroEstimadoFieis,
        int? NumeroHomens,
        int? NumeroMulheres,
        int? NumeroJovens,
        int? NumeroCriancas,
        string? ResponsavelProvincial,
        string? ResponsavelMunicipal,
        string? ResponsavelLocal,
        bool IsActivo,
        DateTime DataCriacao);
}
