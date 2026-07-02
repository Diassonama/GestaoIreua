using IREUA.Application.Abstractions.Services;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using IREUA.WebAPI.Security;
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

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await ObterDocumentosListaAsync(cancellationToken));
    }

    [HttpGet("listar")]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        return Ok(await ObterDocumentosListaAsync(cancellationToken));
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(id, out var documentoId))
        {
            return BadRequest(new { mensagem = "Identificador inválido." });
        }

        var scope = User.GetTenantScope();
        var documento = await _dbContext.DocumentosEmitidos
            .AsNoTracking()
            .Where(documento =>
                documento.Id == documentoId
                && (!scope.ComunidadeId.HasValue || documento.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || documento.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value))
            .Select(documento => new DocumentoEmitidoDetalheDto(
                documento.Id,
                documento.Serie.TemplateId,
                documento.SerieId,
                documento.NumeroDocumento,
                documento.PessoaId,
                documento.Pessoa.Nome,
                documento.ComunidadeId,
                documento.Comunidade.Nome,
                documento.EstruturaIgrejaId,
                documento.EstruturaIgreja != null ? documento.EstruturaIgreja.Nome : null,
                documento.Bairro,
                documento.Rua,
                documento.ValidadeMeses,
                documento.DataEmissao,
                documento.DataInicio,
                documento.DataFim,
                documento.AssinantePrincipalId,
                documento.AssinanteAuxiliarId,
                documento.CodigoValidacao,
                documento.TransacoesFinanceiras.Any()))
            .SingleOrDefaultAsync(cancellationToken);

        return documento is null ? NotFound() : Ok(documento);
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] DocumentosEmitido entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint emitir com DTO.");
    }

    [NonAction]
    public override Task<IActionResult> Update([FromBody] DocumentosEmitido entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Documentos emitidos não usam atualização genérica.");
    }

    [HttpPut]
    public IActionResult Atualizar([FromBody] EmitirDocumentoDto dto)
    {
        return BadRequest(new { mensagem = "Documento emitido não deve ser atualizado diretamente. Continue para o pagamento ou emita um novo documento." });
    }

    [HttpPut("atualizar/{id:int}")]
    public async Task<IActionResult> AtualizarPendente(
        [FromRoute] int id,
        [FromBody] EmitirDocumentoDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var scope = User.GetTenantScope();
            var documento = await _dbContext.DocumentosEmitidos
                .Include(item => item.Serie)
                    .ThenInclude(item => item.Template)
                .Include(item => item.TransacoesFinanceiras)
                .Where(item =>
                    item.Id == id
                    && (!scope.ComunidadeId.HasValue || item.ComunidadeId == scope.ComunidadeId.Value)
                    && (!scope.EstruturaIgrejaId.HasValue || item.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value))
                .SingleOrDefaultAsync(cancellationToken);

            if (documento is null)
            {
                return NotFound(new { mensagem = "Documento não encontrado." });
            }

            if (documento.TransacoesFinanceiras.Any())
            {
                return BadRequest(new { mensagem = "Documento pago não pode ser editado." });
            }

            if (scope.ComunidadeId.HasValue && dto.ComunidadeId != scope.ComunidadeId.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para alterar documentos de outra comunidade." });
            }

            if (scope.EstruturaIgrejaId.HasValue && dto.EstruturaIgrejaId != scope.EstruturaIgrejaId.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para alterar documentos de outra estrutura." });
            }

            if (dto.TemplateId != documento.Serie.TemplateId)
            {
                return BadRequest(new { mensagem = "O tipo de documento não pode ser alterado depois da emissão." });
            }

            var dataFim = documento.DataInicio.AddMonths(dto.ValidadeMeses);
            documento.AtualizarPendente(
                dto.PessoaId,
                dto.ComunidadeId,
                dto.EstruturaIgrejaId,
                documento.Serie.Template.CabecalhoTemplate,
                documento.Serie.Template.ClausulaGarantiaTemplate,
                documento.Serie.Template.ClausulaEncerramentoTemplate,
                dto.Bairro,
                dto.Rua,
                dto.ValidadeMeses,
                dto.AssinantePrincipalId,
                dto.AssinanteAuxiliarId,
                dataFim);

            await _dbContext.SaveChangesAsync(cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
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
            var scope = User.GetTenantScope();

            if (string.Equals(userRole, SecretarioComunidadeRole, StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(userComunidadeClaim) || !int.TryParse(userComunidadeClaim, out var comunidadeIdUtilizador))
                {
                    return Forbid("O seu utilizador não está associado a nenhuma Comunidade.");
                }

                dto = dto with { ComunidadeId = comunidadeIdUtilizador };
            }

            if (scope.ComunidadeId.HasValue && dto.ComunidadeId != scope.ComunidadeId.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para emitir documentos de outra comunidade." });
            }

            if (scope.EstruturaIgrejaId.HasValue && dto.EstruturaIgrejaId != scope.EstruturaIgrejaId.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para emitir documentos de outra estrutura." });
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
        var scope = User.GetTenantScope();
        return _dbContext.TransacoesFinanceiras
            .AsNoTracking()
            .AnyAsync(item =>
                item.DocumentoEmitidoId == documentoId
                && (!scope.ComunidadeId.HasValue || item.DocumentoEmitido!.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || item.DocumentoEmitido!.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value),
                cancellationToken);
    }

    private Task<List<DocumentoEmitidoListaDto>> ObterDocumentosListaAsync(CancellationToken cancellationToken)
    {
        var scope = User.GetTenantScope();
        return _dbContext.DocumentosEmitidos
            .AsNoTracking()
            .Where(documento =>
                (!scope.ComunidadeId.HasValue || documento.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || documento.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value))
            .OrderByDescending(documento => documento.DataEmissao)
            .Select(documento => new DocumentoEmitidoListaDto(
                documento.Id,
                documento.NumeroDocumento,
                documento.Serie.Template.Nome,
                documento.Pessoa.Nome,
                documento.Comunidade.Nome,
                documento.EstruturaIgreja != null ? documento.EstruturaIgreja.Nome : null,
                documento.DataEmissao,
                documento.DataFim,
                documento.CodigoValidacao,
                documento.TransacoesFinanceiras.Any()))
            .ToListAsync(cancellationToken);
    }

    public sealed record DocumentoEmitidoDetalheDto(
        int Id,
        int TemplateId,
        int SerieId,
        string NumeroDocumento,
        int PessoaId,
        string PessoaNome,
        int ComunidadeId,
        string ComunidadeNome,
        int? EstruturaIgrejaId,
        string? EstruturaNome,
        string Bairro,
        string? Rua,
        int ValidadeMeses,
        DateTime DataEmissao,
        DateTime DataInicio,
        DateTime DataFim,
        int AssinantePrincipalId,
        int? AssinanteAuxiliarId,
        Guid CodigoValidacao,
        bool Pago);
}
