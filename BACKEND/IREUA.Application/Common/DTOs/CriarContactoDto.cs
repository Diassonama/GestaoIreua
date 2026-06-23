namespace IREUA.Application.Common.DTOs;

public sealed record CriarContactoDto(
    int TipoContactoId,
    string Valor,
    string ResponsavelLider,
    int? ComunidadeId,
    int? EstruturaIgrejaId
);