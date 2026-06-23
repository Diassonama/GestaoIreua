namespace IREUA.Application.Common.DTOs;

public sealed record CriarAssinanteDocumentoDto(
    string Nome,
    string Cargo,
    string? TituloEclesiastico
);