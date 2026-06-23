using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Endereco")]
public sealed class EnderecoController : LegacyCrudController<Endereco>
{
    private readonly IMediator _mediator;

    public EnderecoController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Endereco entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarEnderecoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new Endereco(dto.MunicipioId, dto.Bairro, dto.Rua);
            var created = await _mediator.Send(new CreateCommand<Endereco>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
