using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using IREUA.WebAPI.Security;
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

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var query = AplicarEscopo(_dbContext.Contactos.AsNoTracking());

        var contactos = await query
            .OrderBy(c => c.TipoContactoId)
            .ThenBy(c => c.Valor)
            .Select(c => new ContactoListaDto(
                c.Id,
                c.TipoContactoId,
                c.Valor,
                c.ResponsavelLider,
                c.ComunidadeId,
                c.EstruturaIgrejaId))
            .ToListAsync(cancellationToken);

        return Ok(contactos);
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(id, out var contactoId))
        {
            return BadRequest(new { mensagem = "Identificador invalido." });
        }

        var contacto = await AplicarEscopo(_dbContext.Contactos.AsNoTracking())
            .Where(c => c.Id == contactoId)
            .Select(c => new ContactoListaDto(
                c.Id,
                c.TipoContactoId,
                c.Valor,
                c.ResponsavelLider,
                c.ComunidadeId,
                c.EstruturaIgrejaId))
            .FirstOrDefaultAsync(cancellationToken);

        return contacto is null ? NotFound() : Ok(contacto);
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
            var comunidadeId = dto.ComunidadeId is > 0 ? dto.ComunidadeId : null;
            var estruturaIgrejaId = dto.EstruturaIgrejaId is > 0 ? dto.EstruturaIgrejaId : null;
            if (!await EscopoPermiteContactoAsync(comunidadeId, estruturaIgrejaId, cancellationToken))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Nao tem permissao para gerir contactos fora do seu escopo." });
            }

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
            var entity = await AplicarEscopo(_dbContext.Contactos)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            var comunidadeId = dto.ComunidadeId is > 0 ? dto.ComunidadeId : null;
            var estruturaIgrejaId = dto.EstruturaIgrejaId is > 0 ? dto.EstruturaIgrejaId : null;
            if (!await EscopoPermiteContactoAsync(comunidadeId, estruturaIgrejaId, cancellationToken))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Nao tem permissao para gerir contactos fora do seu escopo." });
            }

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

    private IQueryable<Contacto> AplicarEscopo(IQueryable<Contacto> query)
    {
        var scope = User.GetTenantScope();
        if (scope.EstruturaIgrejaId.HasValue)
        {
            query = query.Where(c => c.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value);
        }
        else if (scope.ComunidadeId.HasValue)
        {
            query = query.Where(c =>
                c.ComunidadeId == scope.ComunidadeId.Value ||
                c.EstruturaIgreja != null && c.EstruturaIgreja.ComunidadeId == scope.ComunidadeId.Value);
        }

        return query;
    }

    private async Task<bool> EscopoPermiteContactoAsync(int? comunidadeId, int? estruturaIgrejaId, CancellationToken cancellationToken)
    {
        var scope = User.GetTenantScope();
        if (scope.SemRestricao)
        {
            return true;
        }

        if (scope.EstruturaIgrejaId.HasValue)
        {
            return estruturaIgrejaId == scope.EstruturaIgrejaId.Value;
        }

        if (!scope.ComunidadeId.HasValue)
        {
            return false;
        }

        if (!estruturaIgrejaId.HasValue)
        {
            return comunidadeId == scope.ComunidadeId.Value;
        }

        return await _dbContext.EstruturasIgrejas
            .AsNoTracking()
            .AnyAsync(e => e.Id == estruturaIgrejaId.Value && e.ComunidadeId == scope.ComunidadeId.Value, cancellationToken);
    }
}

public sealed record ContactoListaDto(
    int Id,
    int TipoContactoId,
    string Valor,
    string ResponsavelLider,
    int? ComunidadeId,
    int? EstruturaIgrejaId);
