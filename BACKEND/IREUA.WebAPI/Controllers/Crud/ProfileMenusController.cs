using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IREUA.WebAPI.Controllers.Crud;

[ApiController]
[Route("api/ProfileMenus")]
public sealed class ProfileMenusController : ControllerBase
{
    private readonly IREUADbContext _dbContext;

    public ProfileMenusController(IREUADbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var profiles = await _dbContext.Profiles
            .Include(profile => profile.Menus)
            .AsNoTracking()
            .OrderBy(profile => profile.Name)
            .Select(profile => new ProfileMenusResultadoDto(
                profile.Id,
                profile.Name,
                profile.Description,
                profile.Menus
                    .OrderBy(menu => menu.Order)
                    .Select(menu => menu.Id)
                    .ToArray()))
            .ToListAsync(cancellationToken);

        return Ok(profiles);
    }

    [HttpGet("{profileId:int}")]
    public async Task<IActionResult> Obter([FromRoute] int profileId, CancellationToken cancellationToken)
    {
        var profile = await _dbContext.Profiles
            .Include(item => item.Menus)
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == profileId, cancellationToken);

        if (profile is null)
        {
            return NotFound();
        }

        return Ok(new ProfileMenusResultadoDto(
            profile.Id,
            profile.Name,
            profile.Description,
            profile.Menus
                .OrderBy(menu => menu.Order)
                .Select(menu => menu.Id)
                .ToArray()));
    }

    [HttpPut("{profileId:int}")]
    public async Task<IActionResult> Atualizar(
        [FromRoute] int profileId,
        [FromBody] AtualizarProfileMenusDto dto,
        CancellationToken cancellationToken)
    {
        var profile = await _dbContext.Profiles
            .Include(item => item.Menus)
            .FirstOrDefaultAsync(item => item.Id == profileId, cancellationToken);

        if (profile is null)
        {
            return NotFound();
        }

        var menuIds = dto.MenuIds.Distinct().ToArray();
        var menus = await _dbContext.Menus
            .Where(menu => menuIds.Contains(menu.Id))
            .ToListAsync(cancellationToken);

        if (menus.Count != menuIds.Length)
        {
            return BadRequest(new { mensagem = "Um ou mais menus informados não existem." });
        }

        profile.Menus.Clear();

        foreach (var menu in menus.OrderBy(menu => menu.Order))
        {
            profile.Menus.Add(menu);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new ProfileMenusResultadoDto(
            profile.Id,
            profile.Name,
            profile.Description,
            profile.Menus
                .OrderBy(menu => menu.Order)
                .Select(menu => menu.Id)
                .ToArray()));
    }
}

public sealed record AtualizarProfileMenusDto(int[] MenuIds);

public sealed record ProfileMenusResultadoDto(
    int ProfileId,
    string ProfileName,
    string? Description,
    int[] MenuIds);
