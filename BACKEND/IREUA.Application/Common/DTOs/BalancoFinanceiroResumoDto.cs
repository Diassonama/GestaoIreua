namespace IREUA.Application.Common.DTOs;

public sealed record BalancoFinanceiroResumoDto(
    DateTime DataInicio,
    DateTime DataFim,
    decimal TotalArrecadadoCotas,
    decimal TotalArrecadadoTaxas,
    decimal TotalGeral
);
