using IREUA.Application.Common.DTOs;

namespace IREUA.Application.Abstractions.Services;

public interface IFinanceiroService
{
    Task<PagamentoCotaResultadoDto> PagarCotaMensalAsync(
        EfetuarPagamentoCotaDto dto,
        int utilizadorId,
        int? comunidadePermitidaId,
        CancellationToken cancellationToken = default);

    Task<PagamentoDocumentoResultadoDto> PagarDocumentoAsync(
        EfetuarPagamentoDocumentoDto dto,
        int utilizadorId,
        int? comunidadePermitidaId,
        CancellationToken cancellationToken = default);

    Task<ReciboCotaPdfResultadoDto> GerarReciboCotaAsync(
        int transacaoId,
        int? comunidadePermitidaId,
        CancellationToken cancellationToken = default);
}
