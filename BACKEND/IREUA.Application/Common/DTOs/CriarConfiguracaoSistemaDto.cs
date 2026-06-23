namespace IREUA.Application.Common.DTOs;

public sealed record CriarConfiguracaoSistemaDto(
    int AnoExercicio,
    int RegistosPorPagina,
    string TipoReciboPadrao,
    decimal ValorCotaMensalPadrao,
    int DiaVencimentoCota
);