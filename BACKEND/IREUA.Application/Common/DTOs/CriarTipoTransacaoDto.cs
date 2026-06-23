namespace IREUA.Application.Common.DTOs;

public sealed record CriarTipoTransacaoDto(
    string Codigo,
    string Nome,
    string Categoria
);