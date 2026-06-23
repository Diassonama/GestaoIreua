namespace IREUA.Application.Common.DTOs;

public sealed record CriarTemplateDocumentoDto(
    string Nome,
    string CabecalhoTemplate,
    string ClausulaGarantiaTemplate,
    string ClausulaEncerramentoTemplate
);