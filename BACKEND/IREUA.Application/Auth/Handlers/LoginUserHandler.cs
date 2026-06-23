using IREUA.Application.Abstractions.Security;
using IREUA.Application.Auth.Commands;
using IREUA.Application.Auth.DTOs;
using IREUA.Application.Common;

namespace IREUA.Application.Auth.Handlers;

public sealed class LoginUserHandler
{
    private readonly ILegacyAuthService _legacyAuthService;
    private readonly ITokenService _tokenService;

    public LoginUserHandler(
        ILegacyAuthService legacyAuthService,
        ITokenService tokenService)
    {
        _legacyAuthService = legacyAuthService;
        _tokenService = tokenService;
    }

    public async Task<HandlerResult<AuthResponseDto>> HandleAsync(
        LoginUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var user = await _legacyAuthService.ValidateCredentialsAsync(dto.UserNameOrEmail, dto.Password, cancellationToken);

        if (user is null)
        {
            return InvalidCredentials();
        }

        if (!user.IsActive)
        {
            return HandlerResult<AuthResponseDto>.Failure(new Dictionary<string, string[]>
            {
                ["User"] = ["Utilizador inativo."]
            });
        }

        var tokenResult = await _tokenService.GenerateTokensAsync(
            user.Id,
            user.Name,
            user.Email,
            user.RoleName,
            user.ProfileId,
            user.ComunidadeId,
            user.EstruturaIgrejaId,
            cancellationToken);

        return HandlerResult<AuthResponseDto>.Success(new AuthResponseDto(
            tokenResult.AccessToken,
            tokenResult.RefreshToken,
            tokenResult.RefreshTokenExpiresAt,
            user.Id.ToString(),
            user.Name,
            user.Email,
            user.Name,
            user.RoleName,
            user.ProfileId,
            user.ComunidadeId,
            user.EstruturaIgrejaId
        ));
    }

    private static HandlerResult<AuthResponseDto> InvalidCredentials()
    {
        return HandlerResult<AuthResponseDto>.Failure(new Dictionary<string, string[]>
        {
            ["Credentials"] = ["Credenciais inválidas."]
        });
    }
}
