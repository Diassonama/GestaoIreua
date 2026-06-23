namespace IREUA.Application.Common.DTOs;

public sealed record CriarHistoricoFuncaoEclesiasticaDto(
    int PessoaId,
    int FuncaoId,
    DateOnly DataNomeacao,
    string LocalNomeacao,
    string? Oficiante,
    string? Observacoes
);