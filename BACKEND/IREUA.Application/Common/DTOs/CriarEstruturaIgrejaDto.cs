namespace IREUA.Application.Common.DTOs;

public sealed record CriarEstruturaIgrejaDto(
    int ComunidadeId,
    int TipoEstruturaId,
    string Nome,
    string Bairro,
    int MunicipioId,
    string? Rua,
    string? NomeLider,
    int? NumeroEstimadoFieis,
    int? NumeroHomens,
    int? NumeroMulheres,
    int? NumeroJovens,
    int? NumeroCriancas,
    string? ResponsavelProvincial,
    string? ResponsavelMunicipal,
    string? ResponsavelLocal
);
