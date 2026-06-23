using System.Security.Claims;
using IREUA.Application.Abstractions.Security;
using IREUA.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly ILegacyAuthService _legacyAuthService;

    public UsersController(UserManager<User> userManager, ILegacyAuthService legacyAuthService)
    {
        _userManager = userManager;
        _legacyAuthService = legacyAuthService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(userIdClaim, out var legacyUserId))
        {
            var legacyUser = await _legacyAuthService.GetByIdAsync(legacyUserId);
            if (legacyUser is null)
            {
                return Unauthorized();
            }

            return Ok(new
            {
                Id = legacyUser.Id,
                UserName = legacyUser.Name,
                legacyUser.Email,
                NomeCompleto = legacyUser.Name,
                Ativo = legacyUser.IsActive,
                DataCriacao = (DateTime?)null
            });
        }

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(new
        {
            user.Id,
            user.UserName,
            user.Email,
            user.NomeCompleto,
            user.Ativo,
            user.DataCriacao
        });
    }
}
