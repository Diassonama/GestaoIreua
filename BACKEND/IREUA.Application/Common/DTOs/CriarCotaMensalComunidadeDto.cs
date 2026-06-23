namespace IREUA.Application.Common.DTOs;

public sealed record CriarCotaMensalComunidadeDto(
    int ComunidadeId,
    int Mes,
    int Ano,
    decimal ValorObrigatorio,
    DateOnly DataVencimento
);