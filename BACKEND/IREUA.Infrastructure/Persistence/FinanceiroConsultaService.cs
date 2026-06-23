using IREUA.Application.Abstractions.Services;
using IREUA.Application.Common.DTOs;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Persistence;

public sealed class FinanceiroConsultaService : IFinanceiroConsultaService
{
    private readonly IREUADbContext _context;

    public FinanceiroConsultaService(IREUADbContext context)
    {
        _context = context;
    }

    public async Task<MovimentosFinanceirosResultadoDto> ObterMovimentosAsync(
        int? comunidadeId,
        DateTime dataInicio,
        DateTime dataFim,
        int pagina,
        CancellationToken cancellationToken = default)
    {
        ValidarPeriodo(dataInicio, dataFim);

        if (pagina <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pagina), "A página deve ser superior a zero.");
        }

        var tamanhoPagina = await _context.ConfiguracaoSistemas
            .AsNoTracking()
            .OrderBy(config => config.Id)
            .Select(config => config.RegistosPorPagina)
            .FirstOrDefaultAsync(cancellationToken);

        if (tamanhoPagina <= 0)
        {
            tamanhoPagina = 10;
        }

        var inicioConsulta = ObterInicioConsulta(dataInicio);
        var limiteExclusivo = ObterLimiteExclusivo(dataFim);
        var query =
            from transacao in _context.TransacoesFinanceiras.AsNoTracking()
            join tipo in _context.TiposTransacaos.AsNoTracking()
                on transacao.TipoTransacaoId equals tipo.Id
            where transacao.DataRegisto >= inicioConsulta
                && transacao.DataRegisto < limiteExclusivo
            select new
            {
                Transacao = transacao,
                TipoTransacao = tipo.Nome
            };

        if (comunidadeId.HasValue)
        {
            query = query.Where(item => item.Transacao.ComunidadeId == comunidadeId.Value);
        }

        var totalRegistos = await query.CountAsync(cancellationToken);
        var registos = await query
            .OrderByDescending(item => item.Transacao.DataRegisto)
            .ThenByDescending(item => item.Transacao.Id)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .Select(item => new MovimentoFinanceiroDto(
                item.Transacao.Id,
                item.Transacao.ComunidadeId,
                item.Transacao.Comunidade.Nome,
                item.TipoTransacao,
                item.Transacao.Valor,
                item.Transacao.DataRegisto,
                item.Transacao.Descricao,
                item.Transacao.Utilizador.Name,
                item.Transacao.FormaPagamento.Nome))
            .ToListAsync(cancellationToken);

        return new MovimentosFinanceirosResultadoDto(
            registos,
            totalRegistos,
            pagina,
            tamanhoPagina);
    }

    public async Task<BalancoFinanceiroResumoDto> ObterBalancoResumidoAsync(
        int? comunidadeId,
        DateTime dataInicio,
        DateTime dataFim,
        CancellationToken cancellationToken = default)
    {
        ValidarPeriodo(dataInicio, dataFim);

        var inicioConsulta = ObterInicioConsulta(dataInicio);
        var limiteExclusivo = ObterLimiteExclusivo(dataFim);
        var query =
            from transacao in _context.TransacoesFinanceiras.AsNoTracking()
            join tipo in _context.TiposTransacaos.AsNoTracking()
                on transacao.TipoTransacaoId equals tipo.Id
            where transacao.DataRegisto >= inicioConsulta
                && transacao.DataRegisto < limiteExclusivo
            select new
            {
                transacao.ComunidadeId,
                transacao.Valor,
                tipo.Codigo
            };

        if (comunidadeId.HasValue)
        {
            query = query.Where(item => item.ComunidadeId == comunidadeId.Value);
        }

        var totais = await query
            .GroupBy(_ => 1)
            .Select(grupo => new
            {
                Cotas = grupo
                    .Where(item => item.Codigo == "COTA_MENSAL")
                    .Sum(item => item.Valor),
                Taxas = grupo
                    .Where(item => item.Codigo == "TAXA_DOCUMENTO")
                    .Sum(item => item.Valor)
            })
            .SingleOrDefaultAsync(cancellationToken);

        var totalCotas = totais?.Cotas ?? 0;
        var totalTaxas = totais?.Taxas ?? 0;

        return new BalancoFinanceiroResumoDto(
            dataInicio,
            dataFim,
            totalCotas,
            totalTaxas,
            totalCotas + totalTaxas);
    }

    public async Task<ResumoCaixaDto> ObterResumoCaixaAsync(
        int? comunidadeId,
        DateOnly data,
        CancellationToken cancellationToken = default)
    {
        var inicio = ConverterInicioDiaLocalParaUtc(data);
        var fim = ConverterInicioDiaLocalParaUtc(data.AddDays(1));
        var movimentos =
            from transacao in _context.TransacoesFinanceiras.AsNoTracking()
            join tipo in _context.TiposTransacaos.AsNoTracking()
                on transacao.TipoTransacaoId equals tipo.Id
            where transacao.DataRegisto >= inicio && transacao.DataRegisto < fim
            select new
            {
                transacao.ComunidadeId,
                transacao.Valor,
                tipo.Codigo
            };

        if (comunidadeId.HasValue)
        {
            movimentos = movimentos.Where(item => item.ComunidadeId == comunidadeId.Value);
        }

        var totais = await movimentos
            .GroupBy(_ => 1)
            .Select(grupo => new
            {
                Cotas = grupo.Where(item => item.Codigo == "COTA_MENSAL").Sum(item => item.Valor),
                Taxas = grupo.Where(item => item.Codigo == "TAXA_DOCUMENTO").Sum(item => item.Valor),
                Quantidade = grupo.Count()
            })
            .SingleOrDefaultAsync(cancellationToken);

        var dividas = _context.CotasMensaisComunidades
            .AsNoTracking()
            .Where(cota => cota.DataVencimento < data && cota.ValorPago < cota.ValorObrigatorio);
        if (comunidadeId.HasValue)
        {
            dividas = dividas.Where(cota => cota.ComunidadeId == comunidadeId.Value);
        }

        var resumoDividas = await dividas
            .GroupBy(_ => 1)
            .Select(grupo => new
            {
                Total = grupo.Sum(cota => cota.ValorObrigatorio - cota.ValorPago),
                Quantidade = grupo.Count()
            })
            .SingleOrDefaultAsync(cancellationToken);

        var totalCotas = totais?.Cotas ?? 0;
        var totalTaxas = totais?.Taxas ?? 0;
        return new ResumoCaixaDto(
            data,
            totalCotas,
            totalTaxas,
            totalCotas + totalTaxas,
            totais?.Quantidade ?? 0,
            resumoDividas?.Total ?? 0,
            resumoDividas?.Quantidade ?? 0);
    }

    public async Task<IReadOnlyList<CotaFinanceiraDto>> ObterCotasAsync(
        int? comunidadeId,
        int ano,
        string? status,
        CancellationToken cancellationToken = default)
    {
        if (ano < 1900 || ano > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(ano));
        }

        var hoje = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
        var query = _context.CotasMensaisComunidades
            .AsNoTracking()
            .Where(cota => cota.Ano == ano);

        if (comunidadeId.HasValue)
        {
            query = query.Where(cota => cota.ComunidadeId == comunidadeId.Value);
        }

        var filtro = status?.Trim().ToUpperInvariant();
        query = filtro switch
        {
            "DIVIDA" => query.Where(cota => cota.DataVencimento < hoje && cota.ValorPago < cota.ValorObrigatorio),
            "EM_ABERTO" => query.Where(cota => cota.ValorPago < cota.ValorObrigatorio),
            "PAGO" or "PARCIAL" or "PENDENTE" => query.Where(cota => cota.StatusPagamento == filtro),
            _ => query
        };

        return await query
            .OrderBy(cota => cota.Comunidade.Nome)
            .ThenBy(cota => cota.Ano)
            .ThenBy(cota => cota.Mes)
            .Select(cota => new CotaFinanceiraDto(
                cota.Id,
                cota.ComunidadeId,
                cota.Comunidade.Nome,
                cota.Mes,
                cota.Ano,
                cota.ValorObrigatorio,
                cota.ValorPago,
                cota.ValorObrigatorio - cota.ValorPago,
                cota.DataVencimento,
                cota.StatusPagamento,
                cota.NumeroFatura,
                cota.NumeroRecibo,
                cota.DataPagamento,
                cota.DataVencimento < hoje && cota.ValorPago < cota.ValorObrigatorio))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BalanceteRegionalDto>> ObterBalancetePorComunidadeAsync(
        int ano,
        CancellationToken cancellationToken = default)
    {
        if (ano < 1900 || ano > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(ano));
        }

        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        var comunidades = await _context.Comunidades
            .AsNoTracking()
            .OrderBy(comunidade => comunidade.Nome)
            .Select(comunidade => new { comunidade.Id, comunidade.Nome })
            .ToListAsync(cancellationToken);

        var cotasPorComunidade = await _context.CotasMensaisComunidades
            .AsNoTracking()
            .Where(cota => cota.Ano == ano)
            .GroupBy(cota => cota.ComunidadeId)
            .Select(grupo => new
            {
                ComunidadeId = grupo.Key,
                TotalPago = grupo.Sum(cota => cota.ValorPago),
                TotalDivida = grupo.Sum(cota =>
                    cota.DataVencimento < hoje && cota.ValorObrigatorio > cota.ValorPago
                        ? cota.ValorObrigatorio - cota.ValorPago
                        : 0)
            })
            .ToDictionaryAsync(item => item.ComunidadeId, cancellationToken);

        var inicioAno = new DateTime(ano, 1, 1);
        var inicioAnoSeguinte = inicioAno.AddYears(1);
        var taxasPorComunidade = await (
                from transacao in _context.TransacoesFinanceiras.AsNoTracking()
                join tipo in _context.TiposTransacaos.AsNoTracking()
                    on transacao.TipoTransacaoId equals tipo.Id
                where tipo.Codigo == "TAXA_DOCUMENTO"
                    && transacao.DataRegisto >= inicioAno
                    && transacao.DataRegisto < inicioAnoSeguinte
                group transacao by transacao.ComunidadeId
                into grupo
                select new
                {
                    ComunidadeId = grupo.Key,
                    TotalTaxas = grupo.Sum(transacao => transacao.Valor)
                })
            .ToDictionaryAsync(item => item.ComunidadeId, cancellationToken);

        return comunidades
            .Select(comunidade =>
            {
                cotasPorComunidade.TryGetValue(comunidade.Id, out var cotas);
                taxasPorComunidade.TryGetValue(comunidade.Id, out var taxas);

                var totalCotas = cotas?.TotalPago ?? 0;
                var totalDivida = cotas?.TotalDivida ?? 0;
                var totalTaxas = taxas?.TotalTaxas ?? 0;

                return new BalanceteRegionalDto(
                    comunidade.Id,
                    comunidade.Nome,
                    totalCotas,
                    totalDivida,
                    totalTaxas,
                    totalCotas + totalTaxas);
            })
            .ToList();
    }

    private static void ValidarPeriodo(DateTime dataInicio, DateTime dataFim)
    {
        if (dataFim < dataInicio)
        {
            throw new ArgumentException("A data final não pode ser anterior à data inicial.");
        }
    }

    private static DateTime ObterLimiteExclusivo(DateTime dataFim)
    {
        return dataFim.TimeOfDay == TimeSpan.Zero
            ? ConverterInicioDiaLocalParaUtc(DateOnly.FromDateTime(dataFim.Date.AddDays(1)))
            : dataFim.AddTicks(1);
    }

    private static DateTime ObterInicioConsulta(DateTime dataInicio)
    {
        return dataInicio.TimeOfDay == TimeSpan.Zero
            ? ConverterInicioDiaLocalParaUtc(DateOnly.FromDateTime(dataInicio))
            : dataInicio;
    }

    private static DateTime ConverterInicioDiaLocalParaUtc(DateOnly data)
    {
        var local = DateTime.SpecifyKind(data.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
        var fuso = TimeZoneInfo.FindSystemTimeZoneById("Africa/Luanda");
        return TimeZoneInfo.ConvertTimeToUtc(local, fuso);
    }
}
