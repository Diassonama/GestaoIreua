namespace IREUA.Application.Auth.DTOs;

public sealed record RegisterUserDto(
    string NomeCompleto,
    string UserName,
    string Email,
    string Password
);
