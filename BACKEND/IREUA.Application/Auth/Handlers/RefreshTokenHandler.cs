using IREUA.Application.Abstractions.Security;
using IREUA.Application.Auth.Commands;
using IREUA.Application.Auth.DTOs;
using IREUA.Application.Common;

namespace IREUA.Application.Auth.Handlers;

public sealed class RefreshTokenHandler
{
    private readonly ILegacyAuthService _legacyAuthService;
    private readonly ITokenService _tokenService;

    public RefreshTokenHandler(ILegacyAuthService legacyAuthService, ITokenService tokenService)
    {
        _legacyAuthService = legacyAuthService;
        _tokenService = tokenService;
    }

    public async Task<HandlerResult<AuthResponseDto>> HandleAsync(
        RefreshTokenCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;
        var user = await _legacyAuthService.GetByIdAsync(dto.UserId, cancellationToken);

        if (user is null)
        {
            return InvalidRefresh();
        }

        if (!user.IsActive)
        {
            return HandlerResult<AuthResponseDto>.Failure(new Dictionary<string, string[]>
            {
                ["User"] = ["Utilizador inativo."]
            });
        }

        var isValidRefresh = await _tokenService.ValidateRefreshTokenAsync(user.Id, dto.RefreshToken, cancellationToken);
        if (!isValidRefresh)
        {
            return InvalidRefresh();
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

    private static HandlerResult<AuthResponseDto> InvalidRefresh()
    {
        return HandlerResult<AuthResponseDto>.Failure(new Dictionary<string, string[]>
        {
            ["RefreshToken"] = ["Refresh token invalido ou expirado."]
        });
    }
}
