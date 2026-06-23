using IREUA.Application.Abstractions.Security;
using IREUA.Application.Auth.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Security;

public sealed class LegacyAuthService : ILegacyAuthService
{
    private readonly IREUADbContext _legacyDbContext;
    private readonly PasswordHasher<User> _passwordHasher;

    public LegacyAuthService(IREUADbContext legacyDbContext)
    {
        _legacyDbContext = legacyDbContext;
        _passwordHasher = new PasswordHasher<User>();
    }

    public async Task<LegacyAuthUserDto?> ValidateCredentialsAsync(
        string userNameOrEmail,
        string password,
        CancellationToken cancellationToken = default)
    {
        var normalized = userNameOrEmail.Trim().ToLowerInvariant();

        var user = await _legacyDbContext.Users
            .Include(u => u.Profile)
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.Email.ToLower() == normalized || u.Name.ToLower() == normalized,
                cancellationToken);

        if (user is null)
        {
            return null;
        }

        if (!user.IsActive)
        {
            return new LegacyAuthUserDto(
                user.Id,
                user.Name,
                user.Email,
                false,
                user.Profile?.Name ?? string.Empty,
                user.ProfileId,
                user.ComunidadeId,
                user.EstruturaIgrejaId);
        }

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        var validPassword = verifyResult is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded
                            || user.PasswordHash == password;

        if (!validPassword)
        {
            return null;
        }

        return new LegacyAuthUserDto(
            user.Id,
            user.Name,
            user.Email,
            true,
            user.Profile?.Name ?? string.Empty,
            user.ProfileId,
            user.ComunidadeId,
            user.EstruturaIgrejaId);
    }

    public async Task<LegacyAuthUserDto?> GetByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _legacyDbContext.Users
            .Include(u => u.Profile)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
        {
            return null;
        }

        return new LegacyAuthUserDto(
            user.Id,
            user.Name,
            user.Email,
            user.IsActive,
            user.Profile?.Name ?? string.Empty,
            user.ProfileId,
            user.ComunidadeId,
            user.EstruturaIgrejaId);
    }
}
