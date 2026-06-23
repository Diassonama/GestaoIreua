using System.Security.Claims;
using IREUA.Application.Abstractions.Services;
using IREUA.Application.Common.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers;

[ApiController]
[Route("api/Financeiro")]
[Authorize]
public sealed class FinanceiroController : ControllerBase
{
    private const string PerfisFinanceiros = "Administrador,AdminGeral,Secretaria,SecretarioComunidade,LiderComunidade";
    private const string PerfisAdministrativos = "Administrador,AdminGeral";

    private readonly IFinanceiroService _financeiroService;
    private readonly IFinanceiroConsultaService _consultaService;

    public FinanceiroController(
        IFinanceiroService financeiroService,
        IFinanceiroConsultaService consultaService)
    {
        _financeiroService = financeiroService;
        _consultaService = consultaService;
    }

    [HttpPost("cotas/pagar")]
    [Authorize(Roles = PerfisFinanceiros)]
    public async Task<IActionResult> PagarCota(
        [FromBody] EfetuarPagamentoCotaDto dto,
        CancellationToken cancellationToken)
    {
        if (!TryObterUtilizadorId(out var utilizadorId))
        {
            return Unauthorized(new { mensagem = "O token não contém um identificador de utilizador válido." });
        }

        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensagem = "O utilizador não está associado a uma comunidade." });
        }

        try
        {
            var resultado = await _financeiroService.PagarCotaMensalAsync(
                dto,
                utilizadorId,
                escopo.ComunidadeId,
                cancellationToken);

            return Ok(new
            {
                mensagem = "Pagamento registado com sucesso.",
                pagamento = resultado
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost("documentos/pagar")]
    public async Task<IActionResult> PagarDocumento(
        [FromBody] EfetuarPagamentoDocumentoDto dto,
        CancellationToken cancellationToken)
    {
        if (!TryObterUtilizadorId(out var utilizadorId))
        {
            return Unauthorized(new { mensagem = "O token não contém um identificador de utilizador válido." });
        }

        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensagem = "O utilizador não está associado a uma comunidade." });
        }

        try
        {
            var resultado = await _financeiroService.PagarDocumentoAsync(
                dto,
                utilizadorId,
                escopo.ComunidadeId,
                cancellationToken);

            return Ok(new { mensagem = "Pagamento registado com sucesso.", pagamento = resultado });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("movimentos")]
    public async Task<IActionResult> ObterMovimentos(
        [FromQuery] DateTime de,
        [FromQuery] DateTime ate,
        [FromQuery] int pagina = 1,
        CancellationToken cancellationToken = default)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensagem = "O utilizador não está associado a uma comunidade." });
        }

        try
        {
            var resultado = await _consultaService.ObterMovimentosAsync(
                escopo.ComunidadeId,
                de,
                ate,
                pagina,
                cancellationToken);

            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("caixa/resumo")]
    public async Task<IActionResult> ObterResumoCaixa(
        [FromQuery] DateOnly? data,
        [FromQuery] int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "O utilizador não está associado a uma comunidade." });
        }

        try
        {
            var filtroComunidade = escopo.ComunidadeId ?? comunidadeId;
            var dia = data ?? DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
            return Ok(await _consultaService.ObterResumoCaixaAsync(filtroComunidade, dia, cancellationToken));
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("cotas")]
    public async Task<IActionResult> ObterCotas(
        [FromQuery] int ano,
        [FromQuery] string? status,
        [FromQuery] int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "O utilizador não está associado a uma comunidade." });
        }

        try
        {
            var filtroComunidade = escopo.ComunidadeId ?? comunidadeId;
            return Ok(await _consultaService.ObterCotasAsync(filtroComunidade, ano, status, cancellationToken));
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("cotas/transacoes/{transacaoId:int}/recibo")]
    public async Task<IActionResult> BaixarReciboCota(
        [FromRoute] int transacaoId,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "O utilizador não está associado a uma comunidade." });
        }

        try
        {
            var recibo = await _financeiroService.GerarReciboCotaAsync(
                transacaoId,
                escopo.ComunidadeId,
                cancellationToken);
            return File(recibo.PdfBytes, "application/pdf", recibo.FileName);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("balanco")]
    public async Task<IActionResult> ObterBalanco(
        [FromQuery] DateTime de,
        [FromQuery] DateTime ate,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensagem = "O utilizador não está associado a uma comunidade." });
        }

        try
        {
            var resultado = await _consultaService.ObterBalancoResumidoAsync(
                escopo.ComunidadeId,
                de,
                ate,
                cancellationToken);

            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("balancete/{ano:int}")]
    [Authorize(Roles = PerfisAdministrativos)]
    public async Task<IActionResult> ObterBalancete(
        [FromRoute] int ano,
        CancellationToken cancellationToken)
    {
        try
        {
            var resultado = await _consultaService.ObterBalancetePorComunidadeAsync(
                ano,
                cancellationToken);

            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    private bool TryObterUtilizadorId(out int utilizadorId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out utilizadorId) && utilizadorId > 0;
    }

    private (int? ComunidadeId, bool SemComunidade) ObterEscopoComunidade()
    {
        var perfil = User.FindFirstValue(ClaimTypes.Role)
            ?? User.FindFirstValue("Role")
            ?? string.Empty;
        var perfilNormalizado = perfil
            .Replace(" ", string.Empty)
            .Replace("_", string.Empty)
            .Replace("-", string.Empty)
            .ToUpperInvariant();
        if (perfilNormalizado is not ("SECRETARIA" or "SECRETARIOCOMUNIDADE" or "SECRETÁRIOCOMUNIDADE" or "LIDERCOMUNIDADE" or "LÍDERCOMUNIDADE"))
        {
            return (null, false);
        }

        var claim = User.FindFirstValue("ComunidadeId");
        return int.TryParse(claim, out var comunidadeId) && comunidadeId > 0
            ? (comunidadeId, false)
            : (null, true);
    }
}
