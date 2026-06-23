namespace IREUA.Application.Common.DTOs;

public sealed record CriarPatrimonioDto(
    int ComunidadeId,
    int ModeloId,
    string NumeroEtiqueta,
    string EstadoConservacao,
    string? NumeroSerie,
    decimal? ValorAquisicao,
    DateOnly? DataAquisicao,
    string? Observacoes,
    string? FotoUrl
);