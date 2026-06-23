namespace IREUA.Application.Common.DTOs;

public sealed record CriarAnexoMinistroDto(
    int PessoaId,
    int TipoDocumentoId,
    string ArquivoUrl,
    string? Instituicao,
    string? NumeroDocumento,
    int? AnoConclusao
);