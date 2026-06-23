namespace IREUA.Application.Common.DTOs;

public sealed record CriarSerieFinanceiraDto(
    string TipoDocumento,
    int Ano,
    int UltimoNumero
);