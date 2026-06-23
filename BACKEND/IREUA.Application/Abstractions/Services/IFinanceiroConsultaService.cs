using IREUA.Application.Common.DTOs;

namespace IREUA.Application.Abstractions.Services;

public interface IFinanceiroConsultaService
{
    Task<MovimentosFinanceirosResultadoDto> ObterMovimentosAsync(
        int? comunidadeId,
        DateTime dataInicio,
        DateTime dataFim,
        int pagina,
        CancellationToken cancellationToken = default);

    Task<BalancoFinanceiroResumoDto> ObterBalancoResumidoAsync(
        int? comunidadeId,
        DateTime dataInicio,
        DateTime dataFim,
        CancellationToken cancellationToken = default);

    Task<ResumoCaixaDto> ObterResumoCaixaAsync(
        int? comunidadeId,
        DateOnly data,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CotaFinanceiraDto>> ObterCotasAsync(
        int? comunidadeId,
        int ano,
        string? status,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BalanceteRegionalDto>> ObterBalancetePorComunidadeAsync(
        int ano,
        CancellationToken cancellationToken = default);
}
