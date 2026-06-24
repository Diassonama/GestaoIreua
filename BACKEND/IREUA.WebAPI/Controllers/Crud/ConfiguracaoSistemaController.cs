using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Application.Abstractions.Persistence;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/ConfiguracaoSistema")]
public sealed class ConfiguracaoSistemaController : LegacyCrudController<ConfiguracaoSistema>
{
    private readonly IMediator _mediator;
    private readonly IConfiguracaoService _configuracaoService;
    private readonly IREUADbContext _dbContext;

    public ConfiguracaoSistemaController(
        IMediator mediator,
        IConfiguracaoService configuracaoService,
        IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _configuracaoService = configuracaoService;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] ConfiguracaoSistema entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarConfiguracaoSistemaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new ConfiguracaoSistema(
                dto.AnoExercicio,
                dto.RegistosPorPagina,
                dto.TipoReciboPadrao,
                dto.ValorCotaMensalPadrao,
                dto.DiaVencimentoCota);

            var created = await _configuracaoService.CadastrarConfiguracaoSistemaAsync(entity, cancellationToken);
            return Ok(MapConfiguracao(created));
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("atual")]
    public async Task<ActionResult<ConfiguracaoSistemaDto>> ObterAtual(CancellationToken cancellationToken)
    {
        var configuracao = await _dbContext.ConfiguracaoSistemas
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (configuracao is not null)
        {
            return Ok(MapConfiguracao(configuracao));
        }

        var anoAtual = DateTime.UtcNow.Year;
        return Ok(new ConfiguracaoSistemaDto(
            0,
            anoAtual,
            10,
            "RECIBO",
            0,
            10,
            DateTime.UtcNow));
    }

    [HttpPut("atual")]
    public Task<IActionResult> AtualizarAtual([FromBody] CriarConfiguracaoSistemaDto dto, CancellationToken cancellationToken)
    {
        return Cadastrar(dto, cancellationToken);
    }

    [HttpGet("series")]
    public async Task<ActionResult<SeriesConfiguracaoResumoDto>> ListarSeries([FromQuery] int? ano, CancellationToken cancellationToken)
    {
        var anoFiltro = ano ?? await ObterAnoConfiguracaoAsync(cancellationToken);

        var seriesDocumentos = await _dbContext.SeriesDocumentos
            .AsNoTracking()
            .Include(x => x.Template)
            .Where(x => x.Ano == anoFiltro)
            .OrderBy(x => x.Template.Nome)
            .Select(x => new SerieDocumentoResumoDto(
                x.Id,
                x.TemplateId,
                x.Template.Nome,
                x.SiglaDoc,
                x.Serie,
                x.Ano,
                x.Numerador,
                x.DataUltimoDoc,
                x.Ativa))
            .ToListAsync(cancellationToken);

        var seriesFinanceiras = await _dbContext.SeriesFinanceiras
            .AsNoTracking()
            .Where(x => x.Ano == anoFiltro)
            .OrderBy(x => x.TipoDocumento)
            .Select(x => new SerieFinanceiraResumoDto(
                x.Id,
                x.TipoDocumento,
                x.Ano,
                x.UltimoNumero))
            .ToListAsync(cancellationToken);

        return Ok(new SeriesConfiguracaoResumoDto(seriesDocumentos, seriesFinanceiras));
    }

    [HttpPost("reiniciar-series")]
    public async Task<ActionResult<ReiniciarSeriesResultadoDto>> ReiniciarSeries(
        [FromBody] ReiniciarSeriesDto dto,
        CancellationToken cancellationToken)
    {
        if (!dto.ReiniciarDocumentos && !dto.ReiniciarFinanceiras)
        {
            return BadRequest(new { mensagem = "Selecione pelo menos um tipo de serie para reiniciar." });
        }

        if (dto.Ano < 1900)
        {
            return BadRequest(new { mensagem = "Informe um ano de exercicio valido." });
        }

        if (dto.NovoNumero < 0)
        {
            return BadRequest(new { mensagem = "O novo numero da serie nao pode ser negativo." });
        }

        var documentosReiniciados = 0;
        var financeirasReiniciadas = 0;

        if (dto.ReiniciarDocumentos)
        {
            var query = _dbContext.SeriesDocumentos.Where(x => x.Ano == dto.Ano);

            if (dto.TemplateId is > 0)
            {
                query = query.Where(x => x.TemplateId == dto.TemplateId.Value);
            }

            var series = await query.ToListAsync(cancellationToken);
            foreach (var serie in series)
            {
                serie.Reiniciar(dto.NovoNumero);
                serie.Ativar();
            }

            documentosReiniciados = series.Count;
        }

        if (dto.ReiniciarFinanceiras)
        {
            var query = _dbContext.SeriesFinanceiras.Where(x => x.Ano == dto.Ano);

            if (!string.IsNullOrWhiteSpace(dto.TipoDocumento))
            {
                var tipoDocumento = dto.TipoDocumento.Trim().ToUpperInvariant();
                query = query.Where(x => x.TipoDocumento == tipoDocumento);
            }

            var series = await query.ToListAsync(cancellationToken);
            foreach (var serie in series)
            {
                serie.Reiniciar(dto.NovoNumero);
            }

            financeirasReiniciadas = series.Count;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new ReiniciarSeriesResultadoDto(documentosReiniciados, financeirasReiniciadas));
    }

    private async Task<int> ObterAnoConfiguracaoAsync(CancellationToken cancellationToken)
    {
        var ano = await _dbContext.ConfiguracaoSistemas
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => x.AnoExercicio)
            .FirstOrDefaultAsync(cancellationToken);

        return ano > 0 ? ano : DateTime.UtcNow.Year;
    }

    private static ConfiguracaoSistemaDto MapConfiguracao(ConfiguracaoSistema configuracao)
    {
        return new ConfiguracaoSistemaDto(
            configuracao.Id,
            configuracao.AnoExercicio,
            configuracao.RegistosPorPagina,
            configuracao.TipoReciboPadrao,
            configuracao.ValorCotaMensalPadrao,
            configuracao.DiaVencimentoCota,
            configuracao.DataUltimaModificacao);
    }
}
