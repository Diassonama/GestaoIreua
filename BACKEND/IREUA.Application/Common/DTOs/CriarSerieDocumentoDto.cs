namespace IREUA.Application.Common.DTOs;

public sealed record CriarSerieDocumentoDto(
    int TemplateId,
    string SiglaDoc,
    string Serie,
    int Ano,
    int Numerador
);