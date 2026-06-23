using IREUA.Application.Abstractions.Services;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/DocumentosEmitido")]
[Authorize]
public sealed class DocumentosEmitidoController : LegacyCrudController<DocumentosEmitido>
{
    private const string AdminGeralRole = "AdminGeral";
    private const string SecretarioComunidadeRole = "SecretarioComunidade";

    private readonly IDocumentoService _documentoService;
    private readonly IREUADbContext _dbContext;

    public DocumentosEmitidoController(
        IMediator mediator,
        IDocumentoService documentoService,
        IREUADbContext dbContext) : base(mediator)
    {
        _documentoService = documentoService;
        _dbContext = dbContext;
    }

    [HttpGet("listar")]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var documentos = await _dbContext.DocumentosEmitidos
            .AsNoTracking()
            .OrderByDescending(documento => documento.DataEmissao)
            .Select(documento => new DocumentoEmitidoListaDto(
                documento.Id,
                documento.NumeroDocumento,
                documento.Pessoa.Nome,
                documento.Comunidade.Nome,
                documento.EstruturaIgreja != null ? documento.EstruturaIgreja.Nome : null,
                documento.DataEmissao,
                documento.DataFim,
                documento.CodigoValidacao,
                documento.TransacoesFinanceiras.Any()))
            .ToListAsync(cancellationToken);

        return Ok(documentos);
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] DocumentosEmitido entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint emitir com DTO.");
    }


    [HttpPost("emitir")]
  //  [Authorize(Roles = AdminGeralRole + "," + SecretarioComunidadeRole)]
    public async Task<IActionResult> Emitir([FromBody] EmitirDocumentoDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value
                ?? User.FindFirst("Role")?.Value;

            var userComunidadeClaim = User.FindFirst("ComunidadeId")?.Value;

            if (string.Equals(userRole, SecretarioComunidadeRole, StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(userComunidadeClaim) || !int.TryParse(userComunidadeClaim, out var comunidadeIdUtilizador))
                {
                    return Forbid("O seu utilizador não está associado a nenhuma Comunidade.");
                }

                dto = dto with { ComunidadeId = comunidadeIdUtilizador };
            }

            var resultado = await _documentoService.EmitirDocumentoAsync(dto, cancellationToken);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost("cadastrar")]
  //  [Authorize(Roles = AdminGeralRole + "," + SecretarioComunidadeRole)]
    public Task<IActionResult> Cadastrar([FromBody] EmitirDocumentoDto dto, CancellationToken cancellationToken)
    {
        return Emitir(dto, cancellationToken);
    }

    [HttpPost("emitir/pdf")]
  //  [Authorize(Roles = AdminGeralRole + "," + SecretarioComunidadeRole)]
    [Produces("application/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
    public async Task<IActionResult> EmitirPdf([FromBody] EmitirDocumentoDto dto, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
        return Conflict(new { mensagem = "Registe o pagamento da emissão antes de gerar o PDF." });
    }

    [HttpGet("validar-documento/{codigoValidacao:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> ValidarPublico([FromRoute] Guid codigoValidacao, CancellationToken cancellationToken)
    {
        var resultado = await _documentoService.ObterDadosValidacaoPublicaAsync(codigoValidacao, cancellationToken);
        return resultado is null ? NotFound(new { mensagem = "Documento não encontrado." }) : Ok(resultado);
    }

    [HttpGet("{id:int}/credencial")]
    public async Task<IActionResult> ObterCredencial(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        if (!await DocumentoPagoAsync(id, cancellationToken))
        {
            return StatusCode(StatusCodes.Status402PaymentRequired, new { mensagem = "O pagamento desta credencial ainda não foi registado." });
        }

        var resultado = await _documentoService.ObterCredencialAsync(id, cancellationToken);
        return resultado is null ? NotFound(new { mensagem = "Credencial não encontrada." }) : Ok(resultado);
    }

    [HttpGet("validar-credencial/{codigoValidacao:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> ValidarCredencial(
        [FromRoute] Guid codigoValidacao,
        CancellationToken cancellationToken)
    {
        var documentoId = await _dbContext.DocumentosEmitidos
            .Where(item => item.CodigoValidacao == codigoValidacao)
            .Select(item => (int?)item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (!documentoId.HasValue || !await DocumentoPagoAsync(documentoId.Value, cancellationToken))
        {
            return StatusCode(StatusCodes.Status402PaymentRequired, new { mensagem = "O pagamento desta credencial ainda não foi registado." });
        }

        var resultado = await _documentoService.ObterCredencialPorCodigoAsync(codigoValidacao, cancellationToken);
        return resultado is null ? NotFound(new { mensagem = "Credencial não encontrada." }) : Ok(resultado);
    }

    [HttpGet("{id:int}/pdf")]
    [Produces("application/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
    public async Task<IActionResult> AbrirPdf([FromRoute] int id, CancellationToken cancellationToken)
    {
        if (!await DocumentoPagoAsync(id, cancellationToken))
        {
            return StatusCode(StatusCodes.Status402PaymentRequired, new { mensagem = "O pagamento deste documento ainda não foi registado." });
        }

        var resultado = await _documentoService.GerarPdfDocumentoEmitidoAsync(id, cancellationToken);
        if (resultado is null)
        {
            return NotFound(new { mensagem = "Documento não encontrado." });
        }

        return AbrirArquivoPdf(resultado);
    }

    [HttpGet("validar-documento/{codigoValidacao:guid}/pdf")]
    [HttpGet("validar-credencial/{codigoValidacao:guid}/pdf")]
    [AllowAnonymous]
    [Produces("application/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
    public async Task<IActionResult> AbrirPdfPublico([FromRoute] Guid codigoValidacao, CancellationToken cancellationToken)
    {
        var documentoId = await _dbContext.DocumentosEmitidos
            .Where(item => item.CodigoValidacao == codigoValidacao)
            .Select(item => (int?)item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (!documentoId.HasValue || !await DocumentoPagoAsync(documentoId.Value, cancellationToken))
        {
            return StatusCode(StatusCodes.Status402PaymentRequired, new { mensagem = "O pagamento deste documento ainda não foi registado." });
        }

        var resultado = await _documentoService.GerarPdfDocumentoEmitidoPorCodigoAsync(codigoValidacao, cancellationToken);
        if (resultado is null)
        {
            return NotFound(new { mensagem = "Documento não encontrado." });
        }

        return AbrirArquivoPdf(resultado);
    }

    private FileContentResult AbrirArquivoPdf(DocumentoPdfResultadoDto resultado)
    {
        Response.Headers.CacheControl = "no-store";

        return new FileContentResult(resultado.Content, "application/pdf")
        {
            EnableRangeProcessing = true,
            FileDownloadName = resultado.FileName
        };
    }

    private Task<bool> DocumentoPagoAsync(int documentoId, CancellationToken cancellationToken)
    {
        return _dbContext.TransacoesFinanceiras
            .AsNoTracking()
            .AnyAsync(item => item.DocumentoEmitidoId == documentoId, cancellationToken);
    }
}
