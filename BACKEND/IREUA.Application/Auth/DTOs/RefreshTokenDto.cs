namespace IREUA.Application.Auth.DTOs;

public sealed record RefreshTokenDto(
    int UserId,
    string RefreshToken
);
