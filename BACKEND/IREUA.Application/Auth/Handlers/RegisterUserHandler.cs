using IREUA.Application.Abstractions.Security;
using IREUA.Application.Auth.Commands;
using IREUA.Application.Auth.DTOs;
using IREUA.Application.Common;
using IREUA.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace IREUA.Application.Auth.Handlers;

public sealed class RegisterUserHandler
{
    private readonly UserManager<User> _userManager;
    private readonly ITokenService _tokenService;

    public RegisterUserHandler(UserManager<User> userManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<HandlerResult<AuthResponseDto>> HandleAsync(
        RegisterUserCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var existingByUserName = await _userManager.FindByNameAsync(dto.UserName);
        if (existingByUserName is not null)
        {
            return HandlerResult<AuthResponseDto>.Failure(new Dictionary<string, string[]>
            {
                ["UserName"] = ["Nome de utilizador já existe."]
            });
        }

        var existingByEmail = await _userManager.FindByEmailAsync(dto.Email);
        if (existingByEmail is not null)
        {
            return HandlerResult<AuthResponseDto>.Failure(new Dictionary<string, string[]>
            {
                ["Email"] = ["Email já está em uso."]
            });
        }

        var user = new User(dto.UserName, dto.Email, dto.NomeCompleto);

        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            return HandlerResult<AuthResponseDto>.Failure(MapIdentityErrors(createResult.Errors));
        }

        var tokenResult = await _tokenService.GenerateTokensAsync(user, cancellationToken);

        return HandlerResult<AuthResponseDto>.Success(new AuthResponseDto(
            tokenResult.AccessToken,
            tokenResult.RefreshToken,
            tokenResult.RefreshTokenExpiresAt,
            user.Id.ToString(),
            user.UserName ?? string.Empty,
            user.Email ?? string.Empty,
            user.NomeCompleto,
            string.Empty,
            null,
            null,
            null
        ));
    }

    private static Dictionary<string, string[]> MapIdentityErrors(IEnumerable<IdentityError> errors)
    {
        return errors
            .GroupBy(error => string.IsNullOrWhiteSpace(error.Code) ? "Identity" : error.Code)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Description).Distinct().ToArray());
    }
}
