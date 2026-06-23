using IREUA.Application.Auth.DTOs;

namespace IREUA.Application.Abstractions.Security;

public interface ILegacyAuthService
{
    Task<LegacyAuthUserDto?> ValidateCredentialsAsync(string userNameOrEmail, string password, CancellationToken cancellationToken = default);
    Task<LegacyAuthUserDto?> GetByIdAsync(int userId, CancellationToken cancellationToken = default);
}
