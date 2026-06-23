namespace IREUA.Application.Common.DTOs;

public sealed record CriarPrecoDocumentoDto(
    int TemplateId,
    decimal ValorEmissao
);