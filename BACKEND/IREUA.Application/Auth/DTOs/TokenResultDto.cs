namespace IREUA.Application.Auth.DTOs;

public sealed record TokenResultDto(
    string AccessToken,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt
);
