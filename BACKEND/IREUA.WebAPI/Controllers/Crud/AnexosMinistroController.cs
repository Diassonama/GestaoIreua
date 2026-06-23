using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/AnexosMinistro")]
public sealed class AnexosMinistroController : LegacyCrudController<AnexosMinistro>
{
    private readonly IMediator _mediator;

    public AnexosMinistroController(IMediator mediator) : base(mediator)
    {
        _mediator = mediator;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] AnexosMinistro entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarAnexoMinistroDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new AnexosMinistro(dto.PessoaId, dto.TipoDocumentoId, dto.ArquivoUrl, dto.Instituicao, dto.NumeroDocumento, dto.AnoConclusao);
            var created = await _mediator.Send(new CreateCommand<AnexosMinistro>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
