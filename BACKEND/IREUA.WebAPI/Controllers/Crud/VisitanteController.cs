using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Visitante")]
public sealed class VisitanteController : LegacyCrudController<Visitante>
{
    private readonly IMediator _mediator;
    private readonly IREUADbContext _dbContext;

    public VisitanteController(IMediator mediator, IREUADbContext dbContext) : base(mediator)
    {
        _mediator = mediator;
        _dbContext = dbContext;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Visitante entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var visitantes = await _dbContext.Visitantes
            .AsNoTracking()
            .OrderByDescending(item => item.DataVisita)
            .ThenBy(item => item.NomeCompleto)
            .Select(item => new VisitanteListaDto(
                item.Id,
                item.ComunidadeId,
                item.EstruturaIgrejaId,
                item.NomeCompleto,
                item.Telefone,
                item.Email,
                item.Endereco,
                item.DataVisita,
                item.ConvidadoPor,
                item.PedidoOracao,
                item.EstadoIntegracao,
                item.DataRegisto))
            .ToListAsync(cancellationToken);

        return Ok(visitantes);
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(id, out var visitanteId))
        {
            return BadRequest(new { mensagem = "Identificador inválido." });
        }

        var visitante = await _dbContext.Visitantes
            .AsNoTracking()
            .Where(item => item.Id == visitanteId)
            .Select(item => new VisitanteListaDto(
                item.Id,
                item.ComunidadeId,
                item.EstruturaIgrejaId,
                item.NomeCompleto,
                item.Telefone,
                item.Email,
                item.Endereco,
                item.DataVisita,
                item.ConvidadoPor,
                item.PedidoOracao,
                item.EstadoIntegracao,
                item.DataRegisto))
            .SingleOrDefaultAsync(cancellationToken);

        return visitante is null ? NotFound() : Ok(visitante);
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarVisitanteDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new Visitante(
                dto.ComunidadeId,
                dto.NomeCompleto,
                dto.DataVisita,
                dto.EstadoIntegracao,
                dto.Telefone,
                dto.Email,
                dto.Endereco,
                dto.ConvidadoPor,
                dto.PedidoOracao,
                dto.EstruturaIgrejaId is > 0 ? dto.EstruturaIgrejaId : null);

            var created = await _mediator.Send(new CreateCommand<Visitante>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("atualizar/{id:int}")]
    public async Task<IActionResult> Atualizar(
        [FromRoute] int id,
        [FromBody] CriarVisitanteDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var visitante = await _dbContext.Visitantes
                .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

            if (visitante is null)
            {
                return NotFound();
            }

            visitante.AlterarDados(
                dto.ComunidadeId,
                dto.EstruturaIgrejaId is > 0 ? dto.EstruturaIgrejaId : null,
                dto.NomeCompleto,
                dto.DataVisita,
                dto.EstadoIntegracao,
                dto.Telefone,
                dto.Email,
                dto.Endereco,
                dto.ConvidadoPor,
                dto.PedidoOracao);

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Ok(visitante);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    public sealed record VisitanteListaDto(
        int Id,
        int ComunidadeId,
        int? EstruturaIgrejaId,
        string NomeCompleto,
        string? Telefone,
        string? Email,
        string? Endereco,
        DateOnly DataVisita,
        string? ConvidadoPor,
        string? PedidoOracao,
        string EstadoIntegracao,
        DateTime DataRegisto);
}
