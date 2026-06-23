namespace IREUA.Application.Common.DTOs;

public sealed record CotaFinanceiraDto(
    int Id,
    int ComunidadeId,
    string ComunidadeNome,
    int Mes,
    int Ano,
    decimal ValorObrigatorio,
    decimal ValorPago,
    decimal SaldoEmDivida,
    DateOnly DataVencimento,
    string StatusPagamento,
    string? NumeroFatura,
    string? NumeroRecibo,
    DateTime? DataPagamento,
    bool Vencida
);
