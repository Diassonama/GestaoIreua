using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/User")]
public sealed class UserController : LegacyCrudController<User>
{
    private readonly IMediator _mediator;
    private readonly IREUADbContext _dbContext;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public UserController(IMediator mediator, IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] User entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [NonAction]
    public override Task<IActionResult> Update([FromBody] User entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint atualizar com DTO.");
    }

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var users = await _dbContext.Users
            .AsNoTracking()
            .OrderBy(item => item.Name)
            .Select(item => new UserListaDto(
                item.Id,
                item.ProfileId,
                item.Profile.Name,
                item.Name,
                item.Email,
                item.ComunidadeId,
                item.Comunidade != null ? item.Comunidade.Nome : null,
                item.EstruturaIgrejaId,
                item.EstruturaIgreja != null ? item.EstruturaIgreja.Nome : null,
                item.IsActive,
                item.CreatedAt,
                item.ForcarMudarSenha))
            .ToListAsync(cancellationToken);

        return Ok(users);
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(id, out var userId))
        {
            return BadRequest(new { mensagem = "Identificador inválido." });
        }

        var user = await _dbContext.Users
            .AsNoTracking()
            .Where(item => item.Id == userId)
            .Select(item => new UserListaDto(
                item.Id,
                item.ProfileId,
                item.Profile.Name,
                item.Name,
                item.Email,
                item.ComunidadeId,
                item.Comunidade != null ? item.Comunidade.Nome : null,
                item.EstruturaIgrejaId,
                item.EstruturaIgreja != null ? item.EstruturaIgreja.Nome : null,
                item.IsActive,
                item.CreatedAt,
                item.ForcarMudarSenha))
            .SingleOrDefaultAsync(cancellationToken);

        return user is null ? NotFound() : Ok(user);
    }

    [HttpGet("selecionar")]
    public async Task<IActionResult> Selecionar(CancellationToken cancellationToken)
    {
        var users = await _dbContext.Users
            .AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.Name)
            .Select(item => new OpcaoSelecaoDto(item.Id, item.Name, item.ComunidadeId))
            .ToListAsync(cancellationToken);

        return Ok(users);
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarUserDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var password = ObterSenha(dto);
            if (string.IsNullOrWhiteSpace(password))
            {
                return BadRequest(new { mensagem = "Informe a senha inicial do utilizador." });
            }

            if (await EmailExisteAsync(dto.Email, null, cancellationToken))
            {
                return BadRequest(new { mensagem = "Já existe um utilizador com este email." });
            }

            var entity = new User(
                dto.ProfileId,
                dto.Name,
                dto.Email,
                password,
                NormalizarIdOpcional(dto.ComunidadeId),
                NormalizarIdOpcional(dto.EstruturaIgrejaId),
                dto.ForcarMudarSenha);
            entity.DefinirPasswordHash(_passwordHasher.HashPassword(entity, password));
            var created = await _mediator.Send(new CreateCommand<User>(entity), cancellationToken);
            return Ok(new { created.Id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("atualizar/{id:int}")]
    public async Task<IActionResult> Atualizar(
        [FromRoute] int id,
        [FromBody] CriarUserDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = await _dbContext.Users.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
            if (user is null)
            {
                return NotFound();
            }

            if (await EmailExisteAsync(dto.Email, id, cancellationToken))
            {
                return BadRequest(new { mensagem = "Já existe outro utilizador com este email." });
            }

            user.AlterarDados(dto.Name, dto.Email);
            user.AlterarProfile(dto.ProfileId);
            user.AlterarEscopo(NormalizarIdOpcional(dto.ComunidadeId), NormalizarIdOpcional(dto.EstruturaIgrejaId));
            user.DefinirForcarMudarSenha(dto.ForcarMudarSenha);

            var password = ObterSenha(dto);
            if (!string.IsNullOrWhiteSpace(password))
            {
                user.DefinirPasswordHash(_passwordHasher.HashPassword(user, password));
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Ok(new { user.Id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    private Task<bool> EmailExisteAsync(string email, int? ignorarId, CancellationToken cancellationToken)
    {
        var normalizado = email.Trim().ToLowerInvariant();
        return _dbContext.Users.AnyAsync(
            item => item.Email.ToLower() == normalizado && (!ignorarId.HasValue || item.Id != ignorarId.Value),
            cancellationToken);
    }

    private static int? NormalizarIdOpcional(int? id)
    {
        return id is > 0 ? id : null;
    }

    private static string? ObterSenha(CriarUserDto dto)
    {
        return !string.IsNullOrWhiteSpace(dto.Password)
            ? dto.Password
            : dto.PasswordHash;
    }

    public sealed record UserListaDto(
        int Id,
        int ProfileId,
        string ProfileName,
        string Name,
        string Email,
        int? ComunidadeId,
        string? ComunidadeNome,
        int? EstruturaIgrejaId,
        string? EstruturaNome,
        bool IsActive,
        DateTime? CreatedAt,
        bool ForcarMudarSenha);
}
