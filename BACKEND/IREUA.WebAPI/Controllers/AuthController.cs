using IREUA.Application.Auth.Commands;
using IREUA.Application.Auth.DTOs;
using IREUA.Application.Auth.Handlers;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly RegisterUserHandler _registerUserHandler;
    private readonly LoginUserHandler _loginUserHandler;
    private readonly RefreshTokenHandler _refreshTokenHandler;

    public AuthController(
        RegisterUserHandler registerUserHandler,
        LoginUserHandler loginUserHandler,
        RefreshTokenHandler refreshTokenHandler)
    {
        _registerUserHandler = registerUserHandler;
        _loginUserHandler = loginUserHandler;
        _refreshTokenHandler = refreshTokenHandler;
    }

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

    private static ValidationProblemDetails ToValidationDetails(IReadOnlyDictionary<string, string[]> errors)
    {
        return new ValidationProblemDetails(errors.ToDictionary(pair => pair.Key, pair => pair.Value));
    }
}
