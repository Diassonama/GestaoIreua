using IREUA.Application.Abstractions.Persistence;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Persistence;

public sealed class ConfiguracaoService : IConfiguracaoService
{
    private readonly IREUADbContext _context;

    public ConfiguracaoService(IREUADbContext context)
    {
        _context = context;
    }

    public async Task<ConfiguracaoSistema> CadastrarConfiguracaoSistemaAsync(ConfiguracaoSistema entity, CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var existente = await _context.ConfiguracaoSistemas
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                ConfiguracaoSistema configuracaoAtual;

                if (existente is null)
                {
                    await _context.ConfiguracaoSistemas.AddAsync(entity, cancellationToken);
                    configuracaoAtual = entity;
                }

                else
                {
                    existente.Atualizar(
                        entity.AnoExercicio,
                        entity.RegistosPorPagina,
                        entity.TipoReciboPadrao,
                        entity.ValorCotaMensalPadrao,
                        entity.DiaVencimentoCota);
                    configuracaoAtual = existente;
                }

                await _context.SaveChangesAsync(cancellationToken);

                await GarantirSeriesDoAnoAsync(configuracaoAtual.AnoExercicio, cancellationToken);
                await GarantirCotasMensaisDoAnoAsync(configuracaoAtual, cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return configuracaoAtual;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }

    private async Task GarantirSeriesDoAnoAsync(int anoExercicio, CancellationToken cancellationToken)
    {
        var templates = await _context.TemplatesDocumentos
            .AsNoTracking()
            .Select(t => new { t.Id, t.Nome })
            .ToListAsync(cancellationToken);

        var tiposTransacao = await _context.TiposTransacaos
            .AsNoTracking()
            .Select(t => t.Nome)
            .ToListAsync(cancellationToken);

        var templatesComSerieNoAno = await _context.SeriesDocumentos
            .Where(s => s.Ano == anoExercicio)
            .Select(s => s.TemplateId)
            .ToListAsync(cancellationToken);

        var templateIdsComSerie = templatesComSerieNoAno.ToHashSet();

        foreach (var template in templates)
        {
            if (templateIdsComSerie.Contains(template.Id))
            {
                continue;
            }

            var sigla = GerarSiglaDocumento(template.Nome);
            var novaSerie = new SeriesDocumento(template.Id, sigla, "A", anoExercicio, 0);
            await _context.SeriesDocumentos.AddAsync(novaSerie, cancellationToken);
        }

        foreach (var tipo in tiposTransacao)
        {
            var serieFinExiste = await _context.SeriesFinanceiras
                .AnyAsync(s => s.TipoDocumento == tipo && s.Ano == anoExercicio, cancellationToken);

            if (!serieFinExiste)
            {
                var novaSerieFin = new SeriesFinanceira(tipo, anoExercicio, 0);
                await _context.SeriesFinanceiras.AddAsync(novaSerieFin, cancellationToken);
            }

        }
    }
    private async Task GarantirCotasMensaisDoAnoAsync(ConfiguracaoSistema config, CancellationToken cancellationToken)
    {
        var comunidades = await _context.Comunidades
            .AsNoTracking()
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);

        var cotasExistentes = await _context.CotasMensaisComunidades
            .Where(c => c.Ano == config.AnoExercicio)
            .Select(c => new { c.ComunidadeId, c.Mes })
            .ToListAsync(cancellationToken);

        var chavesExistentes = cotasExistentes
            .Select(c => (c.ComunidadeId, c.Mes))
            .ToHashSet();

        foreach (var comunidadeId in comunidades)
        {
            for (var mes = 1; mes <= 12; mes++)
            {
                if (chavesExistentes.Contains((comunidadeId, mes)))
                {
                    continue;
                }

                var ultimoDiaDoMes = DateTime.DaysInMonth(config.AnoExercicio, mes);
                var diaVencimento = Math.Min(config.DiaVencimentoCota, ultimoDiaDoMes);
                var dataVencimento = new DateOnly(config.AnoExercicio, mes, diaVencimento);

                var novaCota = new CotasMensaisComunidade(
                    comunidadeId,
                    mes,
                    config.AnoExercicio,
                    config.ValorCotaMensalPadrao,
                    dataVencimento);

                novaCota.DefinirNumeroFatura($"FT COM{comunidadeId}/{mes}-{config.AnoExercicio}");
                await _context.CotasMensaisComunidades.AddAsync(novaCota, cancellationToken);
            }
        }
    }

    private static string GerarSiglaDocumento(string? nomeTemplate)
    {
        if (string.IsNullOrWhiteSpace(nomeTemplate))
        {
            return "DOC";
        }

        var partes = nomeTemplate
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var iniciais = string.Concat(partes.Select(p => char.ToUpperInvariant(p[0])));
        if (string.IsNullOrWhiteSpace(iniciais))
        {
            iniciais = "DOC";
        }

        return iniciais.Length > 5 ? iniciais[..5] : iniciais;
    }
}
