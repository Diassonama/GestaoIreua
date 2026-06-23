namespace IREUA.Application.Auth.DTOs;

public sealed record MeDto(
    Guid UserId,
    string UserName,
    string Email,
    string NomeCompleto
);
