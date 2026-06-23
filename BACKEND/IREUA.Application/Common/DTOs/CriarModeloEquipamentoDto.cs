namespace IREUA.Application.Common.DTOs;

public sealed record CriarModeloEquipamentoDto(
    int CategoriaId,
    string Marca,
    string NomeModelo,
    string? EspecificacoesTecnicas
);