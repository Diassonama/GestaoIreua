namespace IREUA.Application.Common.DTOs;

public sealed record CriarComunidadeDto(
    string Nome,
    string Bairro,
    int MunicipioId,
    string? Rua,
    string? NomeLider
);