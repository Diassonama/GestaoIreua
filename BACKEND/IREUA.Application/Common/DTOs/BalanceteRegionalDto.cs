namespace IREUA.Application.Common.DTOs;

public sealed record BalanceteRegionalDto(
    int ComunidadeId,
    string ComunidadeNome,
    decimal TotalPagoCotas,
    decimal TotalDividaCotas,
    decimal TotalPagoTaxasDocumentos,
    decimal TotalArrecadadoGeral
);
