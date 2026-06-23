using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using IREUA.Application.Abstractions.Security;
using IREUA.Application.Auth.DTOs;
using IREUA.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace IREUA.Infrastructure.Security;

public sealed class TokenService : ITokenService
{
    private const string LoginProvider = "IREUA";
    private const string RefreshTokenName = "RefreshToken";
    private const string RefreshTokenExpiryName = "RefreshTokenExpiry";

    private readonly IConfiguration _configuration;
    private readonly UserManager<User> _userManager;
    private readonly IMemoryCache _memoryCache;

    public TokenService(IConfiguration configuration, UserManager<User> userManager, IMemoryCache memoryCache)
    {
        _configuration = configuration;
        _userManager = userManager;
        _memoryCache = memoryCache;
    }

    public async Task<TokenResultDto> GenerateTokensAsync(User user, CancellationToken cancellationToken = default)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer não configurado.");
        var audience = jwtSection["Audience"] ?? throw new InvalidOperationException("Jwt:Audience não configurado.");
        var key = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key não configurado.");

        if (key.Length < 32)
        {
            throw new InvalidOperationException("Jwt:Key deve ter no mínimo 32 caracteres.");
        }

        var expiresMinutes = int.TryParse(jwtSection["ExpiresInMinutes"], out var parsed)
            ? parsed
            : 60;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new("nomeCompleto", user.NomeCompleto)
        };

        var userClaims = await _userManager.GetClaimsAsync(user);
        claims.AddRange(userClaims);

        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(expiresMinutes),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = credentials
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var accessToken = tokenHandler.WriteToken(token);

        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshTokenExpiresInDays = int.TryParse(jwtSection["RefreshTokenExpiresInDays"], out var days)
            ? days
            : 7;
        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(refreshTokenExpiresInDays);

        await _userManager.SetAuthenticationTokenAsync(user, LoginProvider, RefreshTokenName, refreshToken);
        await _userManager.SetAuthenticationTokenAsync(
            user,
            LoginProvider,
            RefreshTokenExpiryName,
            refreshTokenExpiresAt.ToString("O"));

        return new TokenResultDto(accessToken, refreshToken, refreshTokenExpiresAt);
    }

    public Task<TokenResultDto> GenerateTokensAsync(
        int userId,
        string userName,
        string email,
        string roleName,
        int profileId,
        int? comunidadeId,
        int? estruturaIgrejaId,
        CancellationToken cancellationToken = default)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer não configurado.");
        var audience = jwtSection["Audience"] ?? throw new InvalidOperationException("Jwt:Audience não configurado.");
        var key = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key não configurado.");

        if (key.Length < 32)
        {
            throw new InvalidOperationException("Jwt:Key deve ter no mínimo 32 caracteres.");
        }

        var expiresMinutes = int.TryParse(jwtSection["ExpiresInMinutes"], out var parsed)
            ? parsed
            : 60;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, userName),
            new(ClaimTypes.Email, email),
            new("nomeCompleto", userName),
            new(ClaimTypes.Role, roleName),
            new("Role", roleName),
            new("ProfileId", profileId.ToString()),
            new("ComunidadeId", comunidadeId?.ToString() ?? string.Empty),
            new("EstruturaIgrejaId", estruturaIgrejaId?.ToString() ?? string.Empty)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(expiresMinutes),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = credentials
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var accessToken = tokenHandler.WriteToken(token);

        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshTokenExpiresInDays = int.TryParse(jwtSection["RefreshTokenExpiresInDays"], out var days)
            ? days
            : 7;
        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(refreshTokenExpiresInDays);

        var cacheKey = GetLegacyRefreshCacheKey(userId, refreshToken);
        _memoryCache.Set(cacheKey, true, refreshTokenExpiresAt);

        return Task.FromResult(new TokenResultDto(accessToken, refreshToken, refreshTokenExpiresAt));
    }

    public async Task<bool> ValidateRefreshTokenAsync(
        User user,
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var storedRefreshToken = await _userManager.GetAuthenticationTokenAsync(user, LoginProvider, RefreshTokenName);
        var storedExpiryValue = await _userManager.GetAuthenticationTokenAsync(user, LoginProvider, RefreshTokenExpiryName);

        if (string.IsNullOrWhiteSpace(storedRefreshToken) || string.IsNullOrWhiteSpace(storedExpiryValue))
        {
            return false;
        }

        if (!DateTime.TryParse(storedExpiryValue, out var storedExpiry))
        {
            return false;
        }

        if (storedExpiry <= DateTime.UtcNow)
        {
            return false;
        }

        return storedRefreshToken == refreshToken;
    }

    public Task<bool> ValidateRefreshTokenAsync(int userId, string refreshToken, CancellationToken cancellationToken = default)
    {
        var cacheKey = GetLegacyRefreshCacheKey(userId, refreshToken);
        var exists = _memoryCache.TryGetValue(cacheKey, out _);
        return Task.FromResult(exists);
    }

    private static string GetLegacyRefreshCacheKey(int userId, string refreshToken)
        => $"legacy-refresh:{userId}:{refreshToken}";
}
