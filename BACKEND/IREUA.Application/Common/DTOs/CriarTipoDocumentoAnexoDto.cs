namespace IREUA.Application.Common.DTOs;

public sealed record CriarTipoDocumentoAnexoDto(
    string Codigo,
    string Nome,
    bool IsObrigatorio
);