namespace IREUA.Application.Common.DTOs;

public sealed record CriarEnderecoDto(
    int MunicipioId,
    string Bairro,
    string? Rua
);