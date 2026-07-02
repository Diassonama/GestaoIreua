namespace IREUA.Application.Common.DTOs;

public sealed record CriarVisitanteDto(
    int ComunidadeId,
    int? EstruturaIgrejaId,
    string NomeCompleto,
    DateOnly DataVisita,
    string EstadoIntegracao,
    string? Telefone,
    string? Email,
    string? Endereco,
    string? ConvidadoPor,
    string? PedidoOracao
);
