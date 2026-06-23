namespace IREUA.Application.Auth.DTOs;

public sealed record AuthResponseDto(
    string Token,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    string UserId,
    string UserName,
    string Email,
    string NomeCompleto,
    string Role,
    int? ProfileId,
    int? ComunidadeId,
    int? EstruturaIgrejaId
);
