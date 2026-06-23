namespace IREUA.Application.Auth.DTOs;

public sealed record LoginDto(
    string UserNameOrEmail,
    string Password
);
