namespace IREUA.Application.Auth.DTOs;

public sealed record LegacyAuthUserDto(
    int Id,
    string Name,
    string Email,
    bool IsActive,
    string RoleName,
    int ProfileId,
    int? ComunidadeId,
    int? EstruturaIgrejaId
);
