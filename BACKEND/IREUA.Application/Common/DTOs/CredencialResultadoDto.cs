namespace IREUA.Application.Common.DTOs;

public sealed record CredencialResultadoDto(
    int Id,
    string IgrejaNome,
    string? Lema,
    string? LogoUrl,
    string Tipo,
    string Codigo,
    string CodigoCredencial,
    string Nome,
    string? LiderResponsavel,
    string? Endereco,
    string? Provincia,
    string? Municipio,
    string Estado,
    DateOnly DataEmissao,
    DateOnly DataValidade,
    string CodigoVerificacao,
    string UrlValidacao,
    string? Website,
    string? Telefone,
    string? Observacao
);
