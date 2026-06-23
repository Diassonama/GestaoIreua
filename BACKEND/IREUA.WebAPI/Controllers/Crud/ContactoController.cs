using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Contacto")]
public sealed class ContactoController : LegacyCrudController<Contacto>
{
    private readonly IMediator _mediator;
    private readonly IREUADbContext _dbContext;

    public ContactoController(IMediator mediator, IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Contacto entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarContactoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new Contacto(dto.TipoContactoId, dto.Valor, dto.ResponsavelLider, dto.ComunidadeId, dto.EstruturaIgrejaId);
            var created = await _mediator.Send(new CreateCommand<Contacto>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("atualizar/{id:int}")]
    public async Task<IActionResult> Atualizar([FromRoute] int id, [FromBody] CriarContactoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await _dbContext.Contactos.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            var comunidadeId = dto.ComunidadeId is > 0 ? dto.ComunidadeId : null;
            var estruturaIgrejaId = dto.EstruturaIgrejaId is > 0 ? dto.EstruturaIgrejaId : null;

            _dbContext.Entry(entity).Property(x => x.TipoContactoId).CurrentValue = dto.TipoContactoId;
            _dbContext.Entry(entity).Property(x => x.Valor).CurrentValue = dto.Valor.Trim();
            _dbContext.Entry(entity).Property(x => x.ResponsavelLider).CurrentValue = dto.ResponsavelLider.Trim();
            _dbContext.Entry(entity).Property(x => x.ComunidadeId).CurrentValue = comunidadeId;
            _dbContext.Entry(entity).Property(x => x.EstruturaIgrejaId).CurrentValue = estruturaIgrejaId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Ok(entity);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
