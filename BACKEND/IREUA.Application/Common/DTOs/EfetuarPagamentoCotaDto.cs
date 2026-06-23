namespace IREUA.Application.Common.DTOs;

public sealed record EfetuarPagamentoCotaDto(
    int CotaId,
    decimal ValorPago,
    int TipoTransacaoId,
    int FormaPagamentoId
);
