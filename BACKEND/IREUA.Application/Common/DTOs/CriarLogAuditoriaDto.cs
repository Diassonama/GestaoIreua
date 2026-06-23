namespace IREUA.Application.Common.DTOs;

public sealed record CriarLogAuditoriaDto(
    int UtilizadorId,
    string Acao,
    string TabelaAfetada,
    string RegistroId,
    string Descricao
);