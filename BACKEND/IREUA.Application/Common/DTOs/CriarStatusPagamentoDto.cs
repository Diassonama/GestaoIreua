namespace IREUA.Application.Common.DTOs;

public sealed record CriarStatusPagamentoDto(
    string Codigo,
    string Nome,
    string? Descricao,
    string? CorHexadecimal
);