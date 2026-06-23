namespace IREUA.Application.Common.DTOs;

public sealed record PagamentoCotaResultadoDto(
    int CotaId,
    int TransacaoId,
    decimal ValorPagoNestaOperacao,
    decimal TotalPago,
    decimal ValorObrigatorio,
    string StatusPagamento,
    string? NumeroRecibo
);
