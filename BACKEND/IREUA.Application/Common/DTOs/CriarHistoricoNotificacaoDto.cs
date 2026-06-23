namespace IREUA.Application.Common.DTOs;

public sealed record CriarHistoricoNotificacaoDto(
    int ComunidadeId,
    string Meio,
    string Destinatario,
    string Mensagem,
    string StatusEnvio,
    string? Assunto
);