namespace IREUA.Application.Common.DTOs;

public sealed record ResumoCaixaDto(
    DateOnly Data,
    decimal TotalCotas,
    decimal TotalTaxasDocumentais,
    decimal TotalCaixa,
    int QuantidadeMovimentos,
    decimal DividaVencida,
    int QuantidadeCotasVencidas
);
