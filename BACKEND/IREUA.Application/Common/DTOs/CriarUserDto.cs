namespace IREUA.Application.Common.DTOs;

public sealed record CriarUserDto(
    int ProfileId,
    string Name,
    string Email,
    string PasswordHash,
    int? ComunidadeId,
    int? EstruturaIgrejaId,
    bool ForcarMudarSenha
);