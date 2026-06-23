namespace IREUA.Application.Common.DTOs;

public sealed record CriarHistoricoLiderComunidadeDto(
    int ComunidadeId,
    int PessoaId,
    DateOnly DataInicio,
    DateOnly? DataFim,
    string? MotivoAlteracao,
    string? Observacoes
);