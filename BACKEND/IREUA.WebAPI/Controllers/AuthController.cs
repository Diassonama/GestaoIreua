using IREUA.Application.Auth.Commands;
using IREUA.Application.Auth.DTOs;
using IREUA.Application.Auth.Handlers;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IREUA.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly RegisterUserHandler _registerUserHandler;
    private readonly LoginUserHandler _loginUserHandler;
    private readonly RefreshTokenHandler _refreshTokenHandler;
    private readonly IREUADbContext _dbContext;

    public AuthController(
        RegisterUserHandler registerUserHandler,
        LoginUserHandler loginUserHandler,
        RefreshTokenHandler refreshTokenHandler,
        IREUADbContext dbContext)
    {
        _registerUserHandler = registerUserHandler;
        _loginUserHandler = loginUserHandler;
        _refreshTokenHandler = refreshTokenHandler;
        _dbContext = dbContext;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto dto, CancellationToken cancellationToken)
    {
        var result = await _registerUserHandler.HandleAsync(new RegisterUserCommand(dto), cancellationToken);
        if (result.Succeeded && result.Data is not null)
        {
            return Ok(result.Data);
        }

        return ValidationProblem(ToValidationDetails(result.Errors));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken cancellationToken)
    {
        var result = await _loginUserHandler.HandleAsync(new LoginUserCommand(dto), cancellationToken);
        if (result.Succeeded && result.Data is not null)
        {
            return Ok(result.Data);
        }

        return ValidationProblem(ToValidationDetails(result.Errors));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto, CancellationToken cancellationToken)
    {
        var result = await _refreshTokenHandler.HandleAsync(new RefreshTokenCommand(dto), cancellationToken);
        if (result.Succeeded && result.Data is not null)
        {
            return Ok(result.Data);
        }

        return ValidationProblem(ToValidationDetails(result.Errors));
    }

    [Authorize]
    [HttpGet("menus")]
    public async Task<ActionResult<IReadOnlyList<AuthMenuDto>>> GetMenus(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await _dbContext.Users
            .AsNoTracking()
            .Include(x => x.Profile)
                .ThenInclude(x => x.Menus)
            .FirstOrDefaultAsync(x => x.Id == userId && x.IsActive, cancellationToken);

        if (user is null)
        {
            return Unauthorized();
        }

        var menus = user.Profile.Menus
            .Where(menu => menu.IsActive && !string.IsNullOrWhiteSpace(menu.Route))
            .OrderBy(menu => menu.Order)
            .ThenBy(menu => menu.Title)
            .Select(menu => new AuthMenuDto(
                menu.Id,
                menu.Title,
                menu.Icon,
                menu.Route,
                menu.ParentId,
                menu.Order))
            .ToList();

        return Ok(menus);
    }

    private static ValidationProblemDetails ToValidationDetails(IReadOnlyDictionary<string, string[]> errors)
    {
        return new ValidationProblemDetails(errors.ToDictionary(pair => pair.Key, pair => pair.Value));
    }

    public sealed record AuthMenuDto(
        int Id,
        string Title,
        string? Icon,
        string? Route,
        int? ParentId,
        int Order);
}
