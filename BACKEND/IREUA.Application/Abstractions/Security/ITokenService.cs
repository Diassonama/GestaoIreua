using IREUA.Application.Auth.DTOs;
using IREUA.Domain.Entities;

namespace IREUA.Application.Abstractions.Security;

public interface ITokenService
{
    Task<TokenResultDto> GenerateTokensAsync(User user, CancellationToken cancellationToken = default);
    Task<TokenResultDto> GenerateTokensAsync(
        int userId,
        string userName,
        string email,
        string roleName,
        int profileId,
        int? comunidadeId,
        int? estruturaIgrejaId,
        CancellationToken cancellationToken = default);
    Task<bool> ValidateRefreshTokenAsync(User user, string refreshToken, CancellationToken cancellationToken = default);
    Task<bool> ValidateRefreshTokenAsync(int userId, string refreshToken, CancellationToken cancellationToken = default);
}
