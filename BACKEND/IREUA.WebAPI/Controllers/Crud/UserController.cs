using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/User")]
public sealed class UserController : LegacyCrudController<User>
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] User entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarUserDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new User(dto.ProfileId, dto.Name, dto.Email, dto.PasswordHash, dto.ComunidadeId, dto.EstruturaIgrejaId, dto.ForcarMudarSenha);
            var created = await _mediator.Send(new CreateCommand<User>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
