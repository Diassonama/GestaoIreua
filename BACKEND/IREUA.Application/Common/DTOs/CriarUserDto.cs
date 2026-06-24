namespace IREUA.Application.Common.DTOs;

public sealed record CriarUserDto
{
    public int ProfileId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string? Password { get; init; }

    public string? PasswordHash { get; init; }

    public int? ComunidadeId { get; init; }

    public int? EstruturaIgrejaId { get; init; }

    public bool ForcarMudarSenha { get; init; }
}
