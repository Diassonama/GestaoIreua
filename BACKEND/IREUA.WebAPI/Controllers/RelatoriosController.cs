using System.Globalization;
using System.Security.Claims;
using System.Text;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace IREUA.WebAPI.Controllers;

[ApiController]
[Route("api/Relatorios")]
[Authorize]
public sealed class RelatoriosController : ControllerBase
{
    private readonly IREUADbContext _dbContext;

    public RelatoriosController(IREUADbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("estruturas-internas")]
    public async Task<IActionResult> ObterEstruturasInternas(
        [FromQuery] int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var filtro = escopo.ComunidadeId ?? comunidadeId;
        return Ok(await ObterEstruturasInternasAsync(filtro, cancellationToken));
    }

    [HttpGet("comunidades")]
    public async Task<IActionResult> ObterComunidades(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        return Ok(await ObterComunidadesAsync(escopo.ComunidadeId, cancellationToken));
    }

    [HttpGet("comunidades-estruturas")]
    public async Task<IActionResult> ObterComunidadesComEstruturas(
        [FromQuery] int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var filtroComunidade = escopo.ComunidadeId ?? comunidadeId;
        if (!filtroComunidade.HasValue)
        {
            return BadRequest(new { mensagem = "Informe a comunidade para filtrar o relatório comunidade estrutura." });
        }

        return Ok(await ObterComunidadesComEstruturasAsync(filtroComunidade.Value, cancellationToken));
    }

    [HttpGet("lugares-culto")]
    public async Task<IActionResult> ObterLugaresCulto(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        return Ok(await ObterLugaresCultoAsync(escopo.ComunidadeId, cancellationToken));
    }

    [HttpGet("ministros-culto")]
    public async Task<IActionResult> ObterMinistrosCulto(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        return Ok(await ObterMinistrosCultoAsync(escopo.ComunidadeId, cancellationToken));
    }

    [HttpGet("fieis")]
    public async Task<IActionResult> ObterFieis(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        return Ok(await ObterFieisAsync(escopo.ComunidadeId, cancellationToken));
    }

    [HttpGet("responsaveis")]
    public async Task<IActionResult> ObterResponsaveis(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        return Ok(await ObterResponsaveisAsync(escopo.ComunidadeId, cancellationToken));
    }

    [HttpGet("estatisticos")]
    public async Task<IActionResult> ObterEstatisticos(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        return Ok(await ObterEstatisticosAsync(escopo.ComunidadeId, cancellationToken));
    }

    [HttpGet("inar-ministros/pdf")]
    public async Task<IActionResult> BaixarPdfInarMinistros(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var pdfBytes = GerarPdfInarMinistros(await ObterMinistrosCultoInarAsync(escopo.ComunidadeId, cancellationToken));
        return File(pdfBytes, "application/pdf", "inar-relacao-nominal-pastores-ministros.pdf");
    }

    [HttpGet("inar-ministerios-comunidades/pdf")]
    public async Task<IActionResult> BaixarPdfInarMinisteriosComunidades(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var pdfBytes = GerarPdfInarMinisteriosComunidades(await ObterEstruturasInternasAsync(escopo.ComunidadeId, cancellationToken));
        return File(pdfBytes, "application/pdf", "inar-mapa-ministerios-comunidades-congregacoes.pdf");
    }

    [HttpGet("inar-lugares-culto/pdf")]
    public async Task<IActionResult> BaixarPdfInarLugaresCulto(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var pdfBytes = GerarPdfInarLugaresCulto(await ObterLugaresCultoAsync(escopo.ComunidadeId, cancellationToken));
        return File(pdfBytes, "application/pdf", "inar-mapa-lugares-culto.pdf");
    }

    [HttpGet("inar-dados-provincia/pdf")]
    public async Task<IActionResult> BaixarPdfInarDadosProvincia(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var pdfBytes = GerarPdfInarDadosProvincia(await ObterDadosProvinciaInarAsync(escopo.ComunidadeId, cancellationToken));
        return File(pdfBytes, "application/pdf", "inar-mapa-dados-provincia.pdf");
    }

    [HttpGet("financeiro-caixa")]
    public async Task<IActionResult> ObterFinanceiroCaixa(
        [FromQuery] DateOnly? data,
        [FromQuery] int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var filtroComunidade = escopo.ComunidadeId ?? comunidadeId;
        var dia = data ?? DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
        return Ok(await ObterRelatorioCaixaAsync(filtroComunidade, dia, cancellationToken));
    }

    [HttpGet("financeiro-movimentos")]
    public async Task<IActionResult> ObterFinanceiroMovimentos(
        [FromQuery] DateTime? de,
        [FromQuery] DateTime? ate,
        [FromQuery] int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var filtroComunidade = escopo.ComunidadeId ?? comunidadeId;
        var periodo = ObterPeriodoFinanceiro(de, ate);
        return Ok(await ObterRelatorioMovimentosAsync(filtroComunidade, periodo.Inicio, periodo.Fim, cancellationToken));
    }

    [HttpGet("financeiro-dividas")]
    public async Task<IActionResult> ObterFinanceiroDividas(
        [FromQuery] int? ano,
        [FromQuery] string? status,
        [FromQuery] int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var filtroComunidade = escopo.ComunidadeId ?? comunidadeId;
        var anoRelatorio = ano ?? DateTime.UtcNow.AddHours(1).Year;
        var statusRelatorio = string.IsNullOrWhiteSpace(status) ? "DIVIDA" : status;
        return Ok(await ObterRelatorioDividasAsync(filtroComunidade, anoRelatorio, statusRelatorio, cancellationToken));
    }

    [HttpGet("financeiro-balancete")]
    public async Task<IActionResult> ObterFinanceiroBalancete(
        [FromQuery] int? ano,
        [FromQuery] int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var filtroComunidade = escopo.ComunidadeId ?? comunidadeId;
        var anoRelatorio = ano ?? DateTime.UtcNow.AddHours(1).Year;
        return Ok(await ObterRelatorioBalanceteAsync(filtroComunidade, anoRelatorio, cancellationToken));
    }

    [HttpGet("{tipo}/pdf")]
    public async Task<IActionResult> BaixarPdf(
        [FromRoute] string tipo,
        [FromQuery] DateOnly? data,
        [FromQuery] DateTime? de,
        [FromQuery] DateTime? ate,
        [FromQuery] int? ano,
        [FromQuery] int? comunidadeId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        var filtroComunidade = escopo.ComunidadeId ?? comunidadeId;
        var normalizado = Normalizar(tipo).Replace("-", string.Empty);
        byte[] pdfBytes;
        string fileName;

        switch (normalizado)
        {
            case "COMUNIDADES":
                var linhasComunidades = await ObterComunidadesAsync(filtroComunidade, cancellationToken);
                pdfBytes = GerarPdfComunidades(linhasComunidades);
                fileName = "relatorio-comunidades.pdf";
                break;

            case "COMUNIDADESESTRUTURAS":
                if (!filtroComunidade.HasValue)
                {
                    return BadRequest(new { mensagem = "Informe a comunidade para filtrar o relatório comunidade estrutura." });
                }

                var nomeComunidade = await _dbContext.Comunidades
                    .AsNoTracking()
                    .Where(item => item.Id == filtroComunidade.Value)
                    .Select(item => item.Nome)
                    .FirstOrDefaultAsync(cancellationToken) ?? $"Comunidade {filtroComunidade.Value}";

                var linhasComunidadeEstrutura = await ObterComunidadesComEstruturasAsync(filtroComunidade.Value, cancellationToken);
                pdfBytes = GerarPdfComunidadesEstruturas(nomeComunidade, linhasComunidadeEstrutura);
                fileName = "relatorio-comunidades-estruturas.pdf";
                break;

            case "ESTRUTURASINTERNAS":
                var filtroEstruturas = escopo.ComunidadeId ?? filtroComunidade;
                var linhasEstruturasInternas = await ObterEstruturasInternasAsync(filtroEstruturas, cancellationToken);
                pdfBytes = GerarPdfEstruturasInternas(linhasEstruturasInternas);
                fileName = "relatorio-estruturas-internas.pdf";
                break;

            case "LUGARESCULTO":
                var linhasLugaresCulto = await ObterLugaresCultoAsync(escopo.ComunidadeId, cancellationToken);
                pdfBytes = GerarPdfLugaresCulto(linhasLugaresCulto);
                fileName = "relatorio-lugares-culto.pdf";
                break;

            case "MINISTROSCULTO":
                pdfBytes = GerarPdf(
                    "Relatorio de ministros de culto",
                    "Identificacao por genero, funcao, nivel de formacao academica e formacao religiosa.",
                    await ObterMinistrosCultoAsync(escopo.ComunidadeId, cancellationToken),
                    new[]
                    {
                        new PdfColumn<MinistroCultoRelatorioDto>("Nome", item => item.Nome),
                        new PdfColumn<MinistroCultoRelatorioDto>("Genero", item => item.Genero),
                        new PdfColumn<MinistroCultoRelatorioDto>("Funcao", item => item.Funcao),
                        new PdfColumn<MinistroCultoRelatorioDto>("Formacao academica", item => item.FormacaoAcademica),
                        new PdfColumn<MinistroCultoRelatorioDto>("Formacao religiosa", item => item.FormacaoReligiosa),
                        new PdfColumn<MinistroCultoRelatorioDto>("Comunidade", item => item.Comunidade),
                        new PdfColumn<MinistroCultoRelatorioDto>("Estrutura", item => item.Estrutura ?? item.EstruturaInterna),
                    });
                fileName = "relatorio-ministros-culto.pdf";
                break;

            case "FIEIS":
                pdfBytes = GerarPdf(
                    "Relatorio de fieis",
                    "Numero estimado por genero, faixa etaria, provincia, municipio e estrutura interna.",
                    await ObterFieisAsync(escopo.ComunidadeId, cancellationToken),
                    new[]
                    {
                        new PdfColumn<FieisRelatorioDto>("Genero", item => item.Genero),
                        new PdfColumn<FieisRelatorioDto>("Faixa etaria", item => item.FaixaEtaria),
                        new PdfColumn<FieisRelatorioDto>("Provincia", item => item.Provincia),
                        new PdfColumn<FieisRelatorioDto>("Municipio", item => item.Municipio),
                        new PdfColumn<FieisRelatorioDto>("Estrutura", item => item.EstruturaInterna),
                        new PdfColumn<FieisRelatorioDto>("Nome", item => item.EstruturaNome),
                        new PdfColumn<FieisRelatorioDto>("N. estimado", item => item.NumeroEstimadoFieis.ToString("N0")),
                    });
                fileName = "relatorio-fieis.pdf";
                break;

            case "RESPONSAVEIS":
                pdfBytes = GerarPdfResponsaveis(await ObterResponsaveisAsync(escopo.ComunidadeId, cancellationToken));
                fileName = "relatorio-responsaveis.pdf";
                break;

            case "ESTATISTICOS":
                var estatisticaSnapshot = await ObterEstatisticaConsolidadaSnapshotAsync(escopo.ComunidadeId, cancellationToken);
                pdfBytes = GerarPdfEstatisticoConsolidado(estatisticaSnapshot);
                fileName = "relatorio-estatistico.pdf";
                break;

            case "INARMINISTROS":
                pdfBytes = GerarPdfInarMinistros(await ObterMinistrosCultoInarAsync(escopo.ComunidadeId, cancellationToken));
                fileName = "inar-relacao-nominal-pastores-ministros.pdf";
                break;

            case "INARMINISTERIOSCOMUNIDADES":
                pdfBytes = GerarPdfInarMinisteriosComunidades(await ObterEstruturasInternasAsync(escopo.ComunidadeId, cancellationToken));
                fileName = "inar-mapa-ministerios-comunidades-congregacoes.pdf";
                break;

            case "INARLUGARESCULTO":
                pdfBytes = GerarPdfInarLugaresCulto(await ObterLugaresCultoAsync(escopo.ComunidadeId, cancellationToken));
                fileName = "inar-mapa-lugares-culto.pdf";
                break;

            case "INARDADOSPROVINCIA":
                pdfBytes = GerarPdfInarDadosProvincia(await ObterDadosProvinciaInarAsync(escopo.ComunidadeId, cancellationToken));
                fileName = "inar-mapa-dados-provincia.pdf";
                break;

            case "FINANCEIROCAIXA":
                var dataCaixa = data ?? DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
                pdfBytes = GerarPdf(
                    "Relatorio diario do caixa",
                    $"Resumo financeiro do dia {dataCaixa:dd/MM/yyyy}.",
                    await ObterRelatorioCaixaAsync(filtroComunidade, dataCaixa, cancellationToken),
                    new[]
                    {
                        new PdfColumn<CaixaRelatorioDto>("Grupo", item => item.Grupo),
                        new PdfColumn<CaixaRelatorioDto>("Indicador", item => item.Indicador),
                        new PdfColumn<CaixaRelatorioDto>("Quantidade", item => item.Quantidade?.ToString("N0")),
                        new PdfColumn<CaixaRelatorioDto>("Valor", item => item.Valor.ToString("N2")),
                    });
                fileName = $"relatorio-caixa-{dataCaixa:yyyyMMdd}.pdf";
                break;

            case "FINANCEIROMOVIMENTOS":
                var periodoMovimentos = ObterPeriodoFinanceiro(de, ate);
                pdfBytes = GerarPdf(
                    "Relatorio de movimentos do caixa",
                    $"Movimentos registados de {periodoMovimentos.Inicio:dd/MM/yyyy} a {periodoMovimentos.Fim:dd/MM/yyyy}.",
                    await ObterRelatorioMovimentosAsync(filtroComunidade, periodoMovimentos.Inicio, periodoMovimentos.Fim, cancellationToken),
                    new[]
                    {
                        new PdfColumn<MovimentoCaixaRelatorioDto>("Data", item => item.DataRegisto.ToString("dd/MM/yyyy HH:mm")),
                        new PdfColumn<MovimentoCaixaRelatorioDto>("Comunidade", item => item.Comunidade),
                        new PdfColumn<MovimentoCaixaRelatorioDto>("Tipo", item => item.TipoTransacao),
                        new PdfColumn<MovimentoCaixaRelatorioDto>("Forma", item => item.FormaPagamento),
                        new PdfColumn<MovimentoCaixaRelatorioDto>("Operador", item => item.Operador),
                        new PdfColumn<MovimentoCaixaRelatorioDto>("Valor", item => item.Valor.ToString("N2")),
                        new PdfColumn<MovimentoCaixaRelatorioDto>("Descricao", item => item.Descricao),
                    });
                fileName = "relatorio-movimentos-caixa.pdf";
                break;

            case "FINANCEIRODIVIDAS":
                var anoDividas = ano ?? DateTime.UtcNow.AddHours(1).Year;
                var statusDividas = string.IsNullOrWhiteSpace(status) ? "DIVIDA" : status;
                pdfBytes = GerarPdf(
                    "Relatorio de dividas de cotas",
                    $"Cotas com saldo pendente no ano {anoDividas}.",
                    await ObterRelatorioDividasAsync(filtroComunidade, anoDividas, statusDividas, cancellationToken),
                    new[]
                    {
                        new PdfColumn<DividaCotaRelatorioDto>("Comunidade", item => item.Comunidade),
                        new PdfColumn<DividaCotaRelatorioDto>("Periodo", item => $"{item.Mes:00}/{item.Ano}"),
                        new PdfColumn<DividaCotaRelatorioDto>("Vencimento", item => item.DataVencimento.ToString("dd/MM/yyyy")),
                        new PdfColumn<DividaCotaRelatorioDto>("Obrigatorio", item => item.ValorObrigatorio.ToString("N2")),
                        new PdfColumn<DividaCotaRelatorioDto>("Pago", item => item.ValorPago.ToString("N2")),
                        new PdfColumn<DividaCotaRelatorioDto>("Divida", item => item.SaldoEmDivida.ToString("N2")),
                        new PdfColumn<DividaCotaRelatorioDto>("Estado", item => item.StatusPagamento),
                    });
                fileName = $"relatorio-dividas-cotas-{anoDividas}.pdf";
                break;

            case "FINANCEIROBALANCETE":
                var anoBalancete = ano ?? DateTime.UtcNow.AddHours(1).Year;
                pdfBytes = GerarPdf(
                    "Balancete financeiro por comunidade",
                    $"Cotas, taxas documentais e dividas do ano {anoBalancete}.",
                    await ObterRelatorioBalanceteAsync(filtroComunidade, anoBalancete, cancellationToken),
                    new[]
                    {
                        new PdfColumn<BalanceteFinanceiroRelatorioDto>("Comunidade", item => item.Comunidade),
                        new PdfColumn<BalanceteFinanceiroRelatorioDto>("Cotas pagas", item => item.TotalPagoCotas.ToString("N2")),
                        new PdfColumn<BalanceteFinanceiroRelatorioDto>("Divida cotas", item => item.TotalDividaCotas.ToString("N2")),
                        new PdfColumn<BalanceteFinanceiroRelatorioDto>("Taxas doc.", item => item.TotalPagoTaxasDocumentos.ToString("N2")),
                        new PdfColumn<BalanceteFinanceiroRelatorioDto>("Total arrecadado", item => item.TotalArrecadadoGeral.ToString("N2")),
                    });
                fileName = $"relatorio-balancete-financeiro-{anoBalancete}.pdf";
                break;

            default:
                return NotFound(new { mensagem = "Relatorio nao encontrado." });
        }

        return File(pdfBytes, "application/pdf", fileName);
    }

    private async Task<List<EstruturaInternaRelatorioDto>> ObterEstruturasInternasAsync(
        int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var comunidades = await _dbContext.Comunidades
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .Include(item => item.Contactos)
                .ThenInclude(item => item.TipoContacto)
            .AsNoTracking()
            .Where(item => comunidadeId == null || item.Id == comunidadeId)
            .Select(item => new EstruturaInternaRelatorioDto(
                0,
                "Comunidade",
                item.CodigoComunidade,
                item.Nome,
                item.Nome,
                item.NomeLider ?? "Não informado",
                ObterTelefoneContacto(item.Contactos),
                MontarEndereco(item.Municipio.Provincia.Provincia1, item.Municipio.Municipio1, item.Bairro, item.Rua),
                string.Empty,
                item.IsActivo ? "ATIVA" : "INATIVA"))
            .ToListAsync(cancellationToken);

        var estruturas = await _dbContext.EstruturasIgrejas
            .Include(item => item.Comunidade)
            .Include(item => item.TipoEstrutura)
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .Include(item => item.Contactos)
                .ThenInclude(item => item.TipoContacto)
            .AsNoTracking()
            .Where(item => comunidadeId == null || item.ComunidadeId == comunidadeId)
            .Select(item => new EstruturaInternaRelatorioDto(
                0,
                item.TipoEstrutura.Nome,
                item.Credencial,
                item.Nome,
                item.Comunidade.Nome,
                item.NomeLider ?? "Não informado",
                ObterTelefoneContacto(item.Contactos),
                MontarEndereco(item.Municipio.Provincia.Provincia1, item.Municipio.Municipio1, item.Bairro, item.Rua),
                string.Empty,
                item.IsActive ? "ATIVA" : "INATIVA"))
            .ToListAsync(cancellationToken);

        var linhas = comunidades
            .Concat(estruturas)
            .OrderBy(item => item.Comunidade)
            .ThenBy(item => item.Tipo)
            .ThenBy(item => item.Nome)
            .ToList();

        return linhas
            .Select((item, index) => item with
            {
                Ordem = index + 1,
                ResponsavelResumo = $"{item.ResponsavelNome}\n{item.ResponsavelContacto}\n{item.ResponsavelEndereco}"
            })
            .ToList();
    }

    private async Task<List<ComunidadeRelatorioDto>> ObterComunidadesAsync(
        int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var comunidades = await _dbContext.Comunidades
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .Include(item => item.EstruturasIgrejas)
            .Include(item => item.Contactos)
                .ThenInclude(item => item.TipoContacto)
            .AsNoTracking()
            .Where(item => comunidadeId == null || item.Id == comunidadeId)
            .OrderBy(item => item.Nome)
            .ToListAsync(cancellationToken);

        return comunidades
            .Select((item, index) => new ComunidadeRelatorioDto(
                index + 1,
                item.Nome,
                item.NomeLider ?? "Não informado",
                ObterTelefoneContacto(item.Contactos),
                $"{item.Municipio.Provincia.Provincia1 ?? "Não informado"}, {item.Municipio.Municipio1 ?? "Não informado"}, {item.Bairro}",
                $"{item.NomeLider ?? "Não informado"}\n{ObterTelefoneContacto(item.Contactos)}\n{item.Municipio.Provincia.Provincia1 ?? "Não informado"}, {item.Municipio.Municipio1 ?? "Não informado"}, {item.Bairro}",
                item.EstruturasIgrejas.Count,
                item.IsActivo ? "ATIVA" : "INATIVA"))
            .ToList();
    }

    private async Task<List<ComunidadeComEstruturaRelatorioDto>> ObterComunidadesComEstruturasAsync(
        int comunidadeId,
        CancellationToken cancellationToken)
    {
        var comunidades = await _dbContext.Comunidades
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .AsNoTracking()
            .Where(item => item.Id == comunidadeId)
            .OrderBy(item => item.Nome)
            .Select(item => new
            {
                item.Id,
                item.Nome,
                Provincia = item.Municipio.Provincia.Provincia1 ?? "Não informado",
                Municipio = item.Municipio.Municipio1 ?? "Não informado"
            })
            .ToListAsync(cancellationToken);

        var estruturas = await _dbContext.EstruturasIgrejas
            .Include(item => item.TipoEstrutura)
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .Include(item => item.Contactos)
                .ThenInclude(item => item.TipoContacto)
            .AsNoTracking()
            .Where(item => item.ComunidadeId == comunidadeId)
            .ToListAsync(cancellationToken);

        var estruturasPorComunidade = estruturas
            .GroupBy(item => item.ComunidadeId)
            .ToDictionary(item => item.Key, item => item.OrderBy(estrutura => estrutura.Nome).ToList());

        var resultado = new List<ComunidadeComEstruturaRelatorioDto>();
        var ordem = 1;
        foreach (var item in comunidades)
        {
            if (!estruturasPorComunidade.TryGetValue(item.Id, out var estruturasDaComunidade) || estruturasDaComunidade.Count == 0)
            {
                resultado.Add(new ComunidadeComEstruturaRelatorioDto(
                    ordem++,
                    item.Nome,
                    "Sem estrutura",
                    "Sem estrutura",
                    "-",
                    "-",
                    "-",
                    "-\n-\n-"));
                continue;
            }

            foreach (var estrutura in estruturasDaComunidade)
            {
                var contacto = ObterTelefoneContacto(estrutura.Contactos);
                var endereco = $"{estrutura.Municipio.Provincia.Provincia1 ?? "Não informado"}, {estrutura.Municipio.Municipio1 ?? "Não informado"}, {estrutura.Bairro}";
                var liderNome = (estrutura.NomeLider ?? "Não informado").ToUpperInvariant();
                resultado.Add(new ComunidadeComEstruturaRelatorioDto(
                    ordem++,
                    item.Nome,
                    estrutura.TipoEstrutura.Nome,
                    estrutura.Nome,
                    liderNome,
                    contacto,
                    endereco,
                    $"{liderNome}\n{contacto}\n{endereco}"));
            }
        }

        return resultado;
    }

    private static string ObterTelefoneContacto(IEnumerable<Contacto> contactos)
    {
        var valor = contactos
            .Where(item => item.TipoContacto?.Nome != null)
            .OrderBy(item => item.Id)
            .FirstOrDefault(item =>
                item.TipoContacto!.Nome.Contains("TELE", StringComparison.OrdinalIgnoreCase)
                || item.TipoContacto.Nome.Contains("WHATS", StringComparison.OrdinalIgnoreCase)
                || item.TipoContacto.Nome.Contains("CEL", StringComparison.OrdinalIgnoreCase))
            ?.Valor;

        return string.IsNullOrWhiteSpace(valor) ? "Não informado" : valor.Trim();
    }

    private async Task<List<LugarCultoRelatorioDto>> ObterLugaresCultoAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var lugares = new List<LugarCultoItem>();

        var comunidades = await _dbContext.Comunidades
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .Include(item => item.Contactos)
                .ThenInclude(item => item.TipoContacto)
            .AsNoTracking()
            .Where(item => item.IsActivo && (comunidadeId == null || item.Id == comunidadeId))
            .ToListAsync(cancellationToken);

        lugares.AddRange(comunidades.Select(item => new LugarCultoItem(
            item.Municipio.Provincia.Provincia1 ?? "Não informado",
            item.Municipio.Municipio1 ?? "Não informado",
            item.Nome,
            item.Bairro,
            item.Rua,
            ObterTelefoneContacto(item.Contactos),
            item.NomeLider ?? string.Empty,
            item.NumeroHomens,
            item.NumeroMulheres,
            item.NumeroJovens,
            item.NumeroCriancas)));

        var estruturas = await _dbContext.EstruturasIgrejas
            .Include(item => item.TipoEstrutura)
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .Include(item => item.Contactos)
                .ThenInclude(item => item.TipoContacto)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        lugares.AddRange(estruturas.Select(item => new LugarCultoItem(
            item.Municipio.Provincia.Provincia1 ?? "Não informado",
            item.Municipio.Municipio1 ?? "Não informado",
            item.Nome,
            item.Bairro,
            item.Rua,
            ObterTelefoneContacto(item.Contactos),
            item.NomeLider ?? string.Empty,
            item.NumeroHomens,
            item.NumeroMulheres,
            item.NumeroJovens,
            item.NumeroCriancas)));

        var resultado = lugares
            .OrderBy(item => item.Provincia)
            .ThenBy(item => item.Municipio)
            .ThenBy(item => item.Nome)
            .Select(item => new LugarCultoRelatorioDto(
                item.Provincia,
                item.Municipio,
                $"{item.Nome} - {MontarEndereco(null, null, item.Bairro, item.Rua)} - {item.Contacto}",
                item.LiderNome,
                item.Contacto,
                item.NumeroHomens,
                item.NumeroMulheres,
                item.NumeroJovens,
                item.NumeroCriancas))
            .ToList();

        return resultado;
    }

    private static byte[] GerarPdfInarMinistros(IReadOnlyList<MinistroCultoInarDto> linhas)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var linhasTabela = PreencherLinhas(linhas, 12);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                ConfigurarPaginaInar(page);
                page.Content().Column(content =>
                {
                    CabecalhoInar(content, "RELAÇÃO NOMINAL GERAL DE DADOS DE PASTORES / MINISTROS DE CULTO", "DADOS PESSOAIS DE CADA PASTOR / MINISTRO DE CULTO");
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(25);
                            columns.RelativeColumn(2.6f);
                            columns.ConstantColumn(36);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.1f);
                            columns.ConstantColumn(45);
                            columns.RelativeColumn(1.15f);
                            columns.RelativeColumn(1.35f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.05f);
                            columns.RelativeColumn(1.25f);
                        });

                        HeaderCell(table, "Nº");
                        HeaderCell(table, "Nome Completo do Ministro de Culto");
                        HeaderCell(table, "Sexo (M/F)");
                        HeaderCell(table, "Título Religioso");
                        HeaderCell(table, "Categoria");
                        HeaderCell(table, "Nacionalidade");
                        HeaderCell(table, "Naturalidade");
                        HeaderCell(table, "Ano/ Nascimento");
                        HeaderCell(table, "N.º do B.I. / Ou Passaporte");
                        HeaderCell(table, "Habilitações Literárias");
                        HeaderCell(table, "Ano de Início/ Ministério");
                        HeaderCell(table, "Tempo de Serviço");
                        HeaderCell(table, "Nível Formação Religiosa");

                        foreach (var item in linhasTabela.Select((valor, index) => new { valor, index }))
                        {
                            BodyCell(table, (item.valor?.Ordem ?? item.index + 1).ToString(CultureInfo.InvariantCulture), true);
                            BodyCell(table, item.valor?.Nome);
                            BodyCell(table, item.valor?.Sexo, true);
                            BodyCell(table, item.valor?.TituloReligioso);
                            BodyCell(table, item.valor?.Categoria);
                            BodyCell(table, item.valor?.Nacionalidade);
                            BodyCell(table, item.valor?.Naturalidade);
                            BodyCell(table, item.valor?.AnoNascimento, true);
                            BodyCell(table, item.valor?.Documento);
                            BodyCell(table, item.valor?.HabilitacoesLiterarias);
                            BodyCell(table, item.valor?.AnoInicioMinisterio, true);
                            BodyCell(table, item.valor?.TempoServico, true);
                            BodyCell(table, item.valor?.NivelFormacaoReligiosa);
                        }
                    });
                    RodapeInar(content);
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdfInarMinisteriosComunidades(IReadOnlyList<EstruturaInternaRelatorioDto> linhas)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var linhasTabela = PreencherLinhas(linhas, 15);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                ConfigurarPaginaInar(page);
                page.Content().Column(content =>
                {
                    CabecalhoInar(content, "MAPA DE DESCRIÇÃO GERAL DOS MINISTÉRIOS / COMUNIDADES / CONGREGAÇÕES", "(descrever por ordem da estrutura eclesiástica existente)");
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(28);
                            columns.RelativeColumn(2.4f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(2.2f);
                            columns.RelativeColumn(1.2f);
                        });

                        HeaderCell(table, "N.º");
                        HeaderCell(table, "DESCRIÇÃO\n(Ministérios, Comunidades, Congregações)");
                        HeaderCell(table, "SEDE\nPROVÍNCIA");
                        HeaderCell(table, "SEDE\nMUNICÍPIO");
                        HeaderCell(table, "N.º DE LUGARES DE CULTO\n(Templos)");
                        HeaderCell(table, "LÍDER\n(Título Religioso e Nome)");
                        HeaderCell(table, "N.º CONTACTOS\nTelemóveis");

                        foreach (var item in linhasTabela.Select((valor, index) => new { valor, index }))
                        {
                            var local = PartesEndereco(item.valor?.ResponsavelEndereco);
                            BodyCell(table, (item.valor?.Ordem ?? item.index + 1).ToString(CultureInfo.InvariantCulture), true);
                            BodyCell(table, item.valor is null ? null : $"{item.valor.Tipo} - {item.valor.Nome}");
                            BodyCell(table, local.Provincia, true);
                            BodyCell(table, local.Municipio, true);
                            BodyCell(table, item.valor is null ? null : "1", true);
                            BodyCell(table, item.valor?.ResponsavelNome);
                            BodyCell(table, item.valor?.ResponsavelContacto, true);
                        }
                    });
                    RodapeInar(content);
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdfInarLugaresCulto(IReadOnlyList<LugarCultoRelatorioDto> linhas)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var linhasComOrdem = linhas.Select((item, index) => new LugarCultoInarDto(index + 1, item)).ToList();
        var linhasTabela = PreencherLinhas(linhasComOrdem, 12);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                ConfigurarPaginaInar(page);
                page.Content().Column(content =>
                {
                    CabecalhoInar(content, "MAPA DE DESCRIÇÃO GERAL DOS LUGARES DE CULTO (TEMPLOS / PARÓQUIAS) POR MINISTÉRIO, COMUNIDADE, CONGREGAÇÃO", "(A descrição das Igrejas Locais deve ser por ordem de Província e Município).");
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(28);
                            columns.RelativeColumn(2.2f);
                            columns.RelativeColumn(1.05f);
                            columns.RelativeColumn(1.05f);
                            columns.ConstantColumn(42);
                            columns.ConstantColumn(42);
                            columns.ConstantColumn(42);
                            columns.ConstantColumn(42);
                            columns.RelativeColumn(2.0f);
                            columns.RelativeColumn(1.1f);
                        });

                        HeaderCell(table, "N.º");
                        HeaderCell(table, "DESIGNAÇÃO\nDOS LUGAR DE CULTO");
                        HeaderCell(table, "LOCALIZAÇÃO\nPROVÍNCIA");
                        HeaderCell(table, "LOCALIZAÇÃO\nSEDE (Município)");
                        HeaderCell(table, "N.º\nHOMENS");
                        HeaderCell(table, "N.º\nMULHERES");
                        HeaderCell(table, "N.º\nJOVENS");
                        HeaderCell(table, "N.º\nCRIANÇAS");
                        HeaderCell(table, "LÍDER OU RESPONSÁVEL LOCAL\nTítulo religioso e NOME COMPLETO");
                        HeaderCell(table, "CONTACTO\nTELEMÓVEL");

                        foreach (var item in linhasTabela.Select((valor, index) => new { valor, index }))
                        {
                            var localizacao = item.valor?.Lugar.Localizacao ?? string.Empty;
                            BodyCell(table, (item.valor?.Ordem ?? item.index + 1).ToString(CultureInfo.InvariantCulture), true);
                            BodyCell(table, ExtrairDesignacaoLugar(localizacao));
                            BodyCell(table, item.valor?.Lugar.Provincia, true);
                            BodyCell(table, item.valor?.Lugar.Municipio, true);
                            BodyCell(table, NumeroOuVazio(item.valor?.Lugar.NumeroHomens), true);
                            BodyCell(table, NumeroOuVazio(item.valor?.Lugar.NumeroMulheres), true);
                            BodyCell(table, NumeroOuVazio(item.valor?.Lugar.NumeroJovens), true);
                            BodyCell(table, NumeroOuVazio(item.valor?.Lugar.NumeroCriancas), true);
                            BodyCell(table, item.valor?.Lugar.LiderNome);
                            BodyCell(table, item.valor?.Lugar.LiderContacto ?? ExtrairContactoLugar(localizacao), true);
                        }
                    });
                    RodapeInar(content);
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdfInarDadosProvincia(IReadOnlyList<DadosProvinciaInarDto> linhas)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var cultura = CultureInfo.GetCultureInfo("pt-PT");
        var total = new DadosProvinciaInarDto(
            0,
            "TOTAL",
            linhas.Sum(item => item.TotalLugaresCulto),
            linhas.Sum(item => item.Ministerios),
            linhas.Sum(item => item.Comunidades),
            linhas.Sum(item => item.Congregacoes),
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                ConfigurarPaginaInar(page);
                page.Content().Column(content =>
                {
                    CabecalhoInar(content, "MAPA DE RESUMO DE DADOS POR PROVÍNCIA", "(A descrição das Igrejas Locais deve ser por ordem).");
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(28);
                            columns.RelativeColumn(1.25f);
                            columns.RelativeColumn(1.25f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.15f);
                            columns.RelativeColumn(1.15f);
                            columns.RelativeColumn(2.0f);
                            columns.ConstantColumn(48);
                            columns.RelativeColumn(1.25f);
                            columns.RelativeColumn(1.35f);
                        });

                        HeaderCell(table, "Nº");
                        HeaderCell(table, "PROVÍNCIA");
                        HeaderCell(table, "TOTAL DE LUGARES DE CULTO/ TEMPLOS");
                        HeaderCell(table, "N.º MINISTÉRIOS");
                        HeaderCell(table, "N.º COMUNIDADES");
                        HeaderCell(table, "N.º CONGREGAÇÕES");
                        HeaderCell(table, "REPRESENTANTE PROVINCIAL\nNOME (Título Religioso)");
                        HeaderCell(table, "SEXO");
                        HeaderCell(table, "NACIONALIDADE");
                        HeaderCell(table, "CONTACTOS TELEFÓNICOS");

                        foreach (var item in linhas)
                        {
                            BodyCell(table, item.Ordem.ToString(CultureInfo.InvariantCulture), true);
                            BodyCell(table, item.Provincia);
                            BodyCell(table, NumeroOuVazio(item.TotalLugaresCulto), true);
                            BodyCell(table, NumeroOuVazio(item.Ministerios), true);
                            BodyCell(table, NumeroOuVazio(item.Comunidades), true);
                            BodyCell(table, NumeroOuVazio(item.Congregacoes), true);
                            BodyCell(table, item.RepresentanteNome);
                            BodyCell(table, item.RepresentanteSexo, true);
                            BodyCell(table, item.RepresentanteNacionalidade, true);
                            BodyCell(table, item.RepresentanteContacto, true);
                        }

                        BodyCell(table, "---", true);
                        BodyCell(table, total.Provincia);
                        BodyCell(table, total.TotalLugaresCulto.ToString("N0", cultura), true);
                        BodyCell(table, total.Ministerios.ToString("N0", cultura), true);
                        BodyCell(table, total.Comunidades.ToString("N0", cultura), true);
                        BodyCell(table, total.Congregacoes.ToString("N0", cultura), true);
                        BodyCell(table, "----------------");
                        BodyCell(table, "---", true);
                        BodyCell(table, "---", true);
                        BodyCell(table, "----------", true);
                    });
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdfLugaresCulto(IReadOnlyList<LugarCultoRelatorioDto> linhas)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
                page.DefaultTextStyle(text => text.FontFamily("Arial").FontSize(9));

                page.Header().Column(header =>
                {
                    header.Item().Text("I.R.E.U.A - Igreja de Reavivamento Espiritual Unida de Angola")
                        .FontSize(11).Bold().FontColor(Colors.Blue.Darken3);
                    header.Item().Text("Relatório de Lugares de Culto").FontSize(13).Bold();
                    header.Item().Text("Agrupado por província e município.").FontSize(9).FontColor(Colors.Grey.Darken2);
                    header.Item().PaddingTop(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(10).Column(column =>
                {
                    if (linhas.Count == 0)
                    {
                        column.Item().Text("Nenhum registo encontrado.");
                        return;
                    }

                    foreach (var provincia in linhas.GroupBy(item => item.Provincia))
                    {
                        column.Item().PaddingTop(4).Text(provincia.Key).Bold().FontSize(12).FontColor(Colors.Blue.Darken3);

                        foreach (var municipio in provincia.GroupBy(item => item.Municipio))
                        {
                            column.Item().PaddingLeft(16).PaddingTop(6).Text(municipio.Key).Bold().FontSize(10);

                            column.Item().PaddingLeft(24).PaddingTop(4).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Localizações").Bold();
                                });

                                foreach (var item in municipio)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Localizacao);
                                }
                            });
                        }
                    }
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Página ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.Span(" de ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf();
    }

    private static string MontarEndereco(string? provincia, string? municipio, string? bairro, string? rua)
    {
        var partes = new List<string>();

        if (!string.IsNullOrWhiteSpace(provincia)) partes.Add(provincia.Trim());
        if (!string.IsNullOrWhiteSpace(municipio)) partes.Add(municipio.Trim());
        if (!string.IsNullOrWhiteSpace(bairro)) partes.Add(bairro.Trim());
        if (!string.IsNullOrWhiteSpace(rua)) partes.Add(rua.Trim());

        return partes.Count == 0 ? "Não informado" : string.Join(", ", partes);
    }

    private async Task<List<MinistroCultoRelatorioDto>> ObterMinistrosCultoAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var pessoas = await _dbContext.Pessoas
            .Include(item => item.TipoPessoa)
            .Include(item => item.Genero)
            .Include(item => item.Pais)
            .Include(item => item.Funcao)
            .Include(item => item.FormacaoAcademicaCadastro)
            .Include(item => item.FormacaoReligiosaCadastro)
            .Include(item => item.Municipio)
                .ThenInclude(item => item!.Provincia)
            .Include(item => item.Comunidade)
            .Include(item => item.EstruturaIgreja)
                .ThenInclude(item => item!.TipoEstrutura)
            .Include(item => item.AnexosMinistros)
                .ThenInclude(item => item.TipoDocumento)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        var ministros = pessoas
            .Where(EhMinistroCulto)
            .Select(item => new MinistroCultoRelatorioDto(
                item.Nome,
                item.Genero.Nome,
                item.Funcao?.Nome ?? "Não informado",
                item.TipoPessoa.Nome,
                ObterFormacaoAcademica(item),
                ObterFormacaoReligiosa(item),
                item.Comunidade.Nome,
                item.EstruturaIgreja?.Nome,
                item.EstruturaIgreja?.TipoEstrutura.Nome ?? "COMUNIDADE"))
            .OrderBy(item => item.Nome)
            .ToList();

        return ministros;
    }

    private async Task<List<MinistroCultoInarDto>> ObterMinistrosCultoInarAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var pessoas = await _dbContext.Pessoas
            .Include(item => item.TipoPessoa)
            .Include(item => item.Genero)
            .Include(item => item.Pais)
            .Include(item => item.Funcao)
            .Include(item => item.FormacaoAcademicaCadastro)
            .Include(item => item.FormacaoReligiosaCadastro)
            .Include(item => item.Municipio)
                .ThenInclude(item => item!.Provincia)
            .Include(item => item.Comunidade)
            .Include(item => item.EstruturaIgreja)
            .Include(item => item.AnexosMinistros)
                .ThenInclude(item => item.TipoDocumento)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        return pessoas
            .Where(EhMinistroCulto)
            .OrderBy(item => item.Nome)
            .Select((item, index) => new MinistroCultoInarDto(
                index + 1,
                item.Nome,
                AbreviarGenero(item.Genero.Nome),
                item.Funcao?.Nome ?? item.TipoPessoa.Nome,
                item.TipoPessoa.Nome,
                item.Pais?.PaisNome ?? item.Nacionalidade ?? string.Empty,
                item.Municipio?.Provincia?.Provincia1 ?? string.Empty,
                item.DataNascimento?.Year.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
                item.NumeroDocumento ?? string.Empty,
                ObterFormacaoAcademica(item),
                item.AnoInicioMinisterio?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
                CalcularTempoServico(item.AnoInicioMinisterio),
                ObterFormacaoReligiosa(item)))
            .ToList();
    }

    private static string CalcularTempoServico(int? anoInicioMinisterio)
    {
        if (anoInicioMinisterio is null)
        {
            return string.Empty;
        }

        var anos = DateTime.UtcNow.AddHours(1).Year - anoInicioMinisterio.Value;
        return anos < 0 ? string.Empty : anos.ToString(CultureInfo.InvariantCulture);
    }

    private async Task<List<DadosProvinciaInarDto>> ObterDadosProvinciaInarAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var comunidades = await _dbContext.Comunidades
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .Include(item => item.Contactos)
                .ThenInclude(item => item.TipoContacto)
            .AsNoTracking()
            .Where(item => item.IsActivo && (comunidadeId == null || item.Id == comunidadeId))
            .ToListAsync(cancellationToken);

        var estruturas = await _dbContext.EstruturasIgrejas
            .Include(item => item.TipoEstrutura)
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .Include(item => item.Contactos)
                .ThenInclude(item => item.TipoContacto)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        var pessoas = await _dbContext.Pessoas
            .Include(item => item.Genero)
            .Include(item => item.Pais)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        var provinciasOficiais = new[]
        {
            "BENGO", "BENGUELA", "BIE", "CABINDA", "CUANDO", "CUANZA NORTE",
            "CUANZA SUL", "CUBANGO", "CUNENE", "HUAMBO", "HUILA", "ICOLO E BENGO",
            "LUANDA", "LUNDA NORTE", "LUNDA SUL", "MALANJE", "MOXICO", "MOXICO LESTE",
            "NAMIBE", "UIGE", "ZAIRE"
        };

        var resultado = new List<DadosProvinciaInarDto>();

        foreach (var provincia in provinciasOficiais)
        {
            var comunidadesProvincia = comunidades
                .Where(item => Normalizar(item.Municipio.Provincia.Provincia1) == Normalizar(provincia))
                .ToList();
            var estruturasProvincia = estruturas
                .Where(item => Normalizar(item.Municipio.Provincia.Provincia1) == Normalizar(provincia))
                .ToList();
            var representante = comunidadesProvincia
                .Select(item => item.ResponsavelProvincial)
                .Concat(estruturasProvincia.Select(item => item.ResponsavelProvincial))
                .FirstOrDefault(item => !string.IsNullOrWhiteSpace(item)) ?? string.Empty;
            var pessoaRepresentante = pessoas
                .FirstOrDefault(item => !string.IsNullOrWhiteSpace(representante) && Normalizar(item.Nome) == Normalizar(representante));
            var contacto = comunidadesProvincia
                .Select(item => ObterTelefoneContacto(item.Contactos))
                .Concat(estruturasProvincia.Select(item => ObterTelefoneContacto(item.Contactos)))
                .FirstOrDefault(item => !string.IsNullOrWhiteSpace(item) && item != "Não informado") ?? string.Empty;

            resultado.Add(new DadosProvinciaInarDto(
                resultado.Count + 1,
                provincia,
                comunidadesProvincia.Count + estruturasProvincia.Count,
                estruturasProvincia.Count(item => Normalizar(item.TipoEstrutura.Nome).Contains("MINISTER")),
                comunidadesProvincia.Count,
                estruturasProvincia.Count(item => Normalizar(item.TipoEstrutura.Nome).Contains("CONGREG")),
                representante,
                AbreviarGenero(pessoaRepresentante?.Genero.Nome),
                pessoaRepresentante?.Pais?.PaisNome ?? pessoaRepresentante?.Nacionalidade ?? string.Empty,
                contacto));
        }

        return resultado;
    }

    private async Task<List<FieisRelatorioDto>> ObterFieisAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
        var pessoas = await _dbContext.Pessoas
            .Include(item => item.Genero)
            .Include(item => item.Comunidade)
                .ThenInclude(item => item.Municipio)
                    .ThenInclude(item => item.Provincia)
            .Include(item => item.EstruturaIgreja)
                .ThenInclude(item => item!.TipoEstrutura)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        var resultado = pessoas
            .GroupBy(item => new
            {
                Genero = item.Genero.Nome,
                FaixaEtaria = ObterFaixaEtaria(item.DataNascimento, hoje),
                Provincia = item.Comunidade.Municipio.Provincia.Provincia1 ?? "Não informado",
                Municipio = item.Comunidade.Municipio.Municipio1 ?? "Não informado",
                EstruturaInterna = item.EstruturaIgreja?.TipoEstrutura.Nome ?? "COMUNIDADE",
                EstruturaNome = item.EstruturaIgreja?.Nome ?? item.Comunidade.Nome
            })
            .Select(grupo => new FieisRelatorioDto(
                grupo.Key.Genero,
                grupo.Key.FaixaEtaria,
                grupo.Key.Provincia,
                grupo.Key.Municipio,
                grupo.Key.EstruturaInterna,
                grupo.Key.EstruturaNome,
                grupo.Sum(item => item.EstruturaIgreja?.NumeroEstimadoFieis ?? item.Comunidade.NumeroEstimadoFieis ?? 1)))
            .OrderBy(item => item.Provincia)
            .ThenBy(item => item.Municipio)
            .ThenBy(item => item.EstruturaInterna)
            .ThenBy(item => item.Genero)
            .ToList();

        return resultado;
    }

    private async Task<List<ResponsavelRelatorioDto>> ObterResponsaveisAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var estruturas = await _dbContext.EstruturasIgrejas
            .Include(item => item.Comunidade)
            .Include(item => item.TipoEstrutura)
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .Include(item => item.Contactos)
                .ThenInclude(item => item.TipoContacto)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        return estruturas
            .Select(item => CriarLinhaResponsavel(
                item.Municipio.Provincia.Provincia1 ?? "Não informado",
                item.Municipio.Municipio1 ?? "Não informado",
                item.Comunidade.Nome,
                item.Nome,
                item.TipoEstrutura.Nome,
                ObterNomeResponsavel(
                    item.ResponsavelLocal,
                    item.NomeLider,
                    item.ResponsavelMunicipal,
                    item.ResponsavelProvincial),
                ObterTelefoneContacto(item.Contactos),
                MontarEndereco(item.Municipio.Provincia.Provincia1, item.Municipio.Municipio1, item.Bairro, item.Rua)))
            .OrderBy(item => item.Provincia)
            .ThenBy(item => item.Municipio)
            .ThenBy(item => item.Comunidade)
            .ThenBy(item => item.Estrutura)
            .ToList();
    }

    private static ResponsavelRelatorioDto CriarLinhaResponsavel(
        string provincia,
        string municipio,
        string comunidade,
        string estrutura,
        string tipoEstrutura,
        string responsavelNome,
        string responsavelContacto,
        string responsavelEndereco)
    {
        return new ResponsavelRelatorioDto(
            provincia,
            municipio,
            comunidade,
            estrutura,
            tipoEstrutura,
            responsavelNome,
            responsavelContacto,
            responsavelEndereco,
            $"{responsavelNome}\n{responsavelContacto}\n{responsavelEndereco}");
    }

    private static string ObterNomeResponsavel(params string?[] nomes)
    {
        foreach (var nome in nomes)
        {
            if (!string.IsNullOrWhiteSpace(nome))
            {
                return nome.Trim();
            }
        }

        return "Não informado";
    }

    private async Task<List<EstatisticaConsolidadaRelatorioDto>> ObterEstatisticosAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var snapshot = await ObterEstatisticaConsolidadaSnapshotAsync(comunidadeId, cancellationToken);
        var resultado = new List<EstatisticaConsolidadaRelatorioDto>();
        var ordem = 1;

        resultado.Add(new EstatisticaConsolidadaRelatorioDto(
            ordem++,
            "GERAL",
            "TODAS",
            "TODOS",
            snapshot.ResumoGeral.Comunidades,
            snapshot.ResumoGeral.Estruturas,
            snapshot.ResumoGeral.Servos,
            snapshot.ResumoGeral.MembrosEstimados,
            snapshot.ResumoGeral.Masculino,
            snapshot.ResumoGeral.Feminino,
            snapshot.ResumoGeral.Outros,
            snapshot.ResumoGeral.Faixa0A17,
            snapshot.ResumoGeral.Faixa18A35,
            snapshot.ResumoGeral.Faixa36A59,
            snapshot.ResumoGeral.Faixa60Mais));

        foreach (var item in snapshot.PorProvincia)
        {
            resultado.Add(new EstatisticaConsolidadaRelatorioDto(
                ordem++,
                "PROVÍNCIA",
                item.Provincia,
                "TODOS",
                item.Comunidades,
                item.Estruturas,
                item.Servos,
                item.MembrosEstimados,
                item.Masculino,
                item.Feminino,
                item.Outros,
                item.Faixa0A17,
                item.Faixa18A35,
                item.Faixa36A59,
                item.Faixa60Mais));
        }

        foreach (var item in snapshot.PorProvinciaMunicipio)
        {
            resultado.Add(new EstatisticaConsolidadaRelatorioDto(
                ordem++,
                "PROVÍNCIA/MUNICÍPIO",
                item.Provincia,
                item.Municipio,
                item.Comunidades,
                item.Estruturas,
                item.Servos,
                item.MembrosEstimados,
                item.Masculino,
                item.Feminino,
                item.Outros,
                item.Faixa0A17,
                item.Faixa18A35,
                item.Faixa36A59,
                item.Faixa60Mais));
        }

        return resultado;
    }

    private async Task<EstatisticaConsolidadaSnapshotDto> ObterEstatisticaConsolidadaSnapshotAsync(
        int? comunidadeId,
        CancellationToken cancellationToken)
    {
        var comunidades = await _dbContext.Comunidades
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .AsNoTracking()
            .Where(item => comunidadeId == null || item.Id == comunidadeId)
            .ToListAsync(cancellationToken);

        var estruturas = await _dbContext.EstruturasIgrejas
            .Include(item => item.TipoEstrutura)
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .AsNoTracking()
            .Where(item => comunidadeId == null || item.ComunidadeId == comunidadeId)
            .ToListAsync(cancellationToken);

        var pessoas = await _dbContext.Pessoas
            .Include(item => item.Genero)
            .Include(item => item.Comunidade)
                .ThenInclude(item => item.Municipio)
                    .ThenInclude(item => item.Provincia)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        var hoje = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
        static string NomeProvincia(Municipio municipio) => municipio.Provincia.Provincia1 ?? "Não informado";
        static string NomeMunicipio(Municipio municipio) => municipio.Municipio1 ?? "Não informado";

        static (int Masculino, int Feminino, int Outros) Genero(IEnumerable<Pessoa> lista)
        {
            var masculino = 0;
            var feminino = 0;
            var outros = 0;

            foreach (var item in lista)
            {
                var nome = item.Genero.Nome ?? string.Empty;
                if (nome.Contains("MASC", StringComparison.OrdinalIgnoreCase)) masculino++;
                else if (nome.Contains("FEM", StringComparison.OrdinalIgnoreCase)) feminino++;
                else outros++;
            }

            return (masculino, feminino, outros);
        }

        static (int A0A17, int A18A35, int A36A59, int A60Mais) Faixas(IEnumerable<Pessoa> lista, DateOnly referencia)
        {
            var a0a17 = 0;
            var a18a35 = 0;
            var a36a59 = 0;
            var a60mais = 0;

            foreach (var item in lista)
            {
                var faixa = ObterFaixaEtaria(item.DataNascimento, referencia);
                if (faixa == "0-17") a0a17++;
                else if (faixa == "18-35") a18a35++;
                else if (faixa == "36-59") a36a59++;
                else if (faixa == "60+") a60mais++;
            }

            return (a0a17, a18a35, a36a59, a60mais);
        }

        var comunidadesAtivas = comunidades.Where(item => item.IsActivo).ToList();
        var estruturasAtivas = estruturas.Where(item => item.IsActive).ToList();

        var membrosEstimadosGeral = comunidadesAtivas.Sum(item => item.NumeroEstimadoFieis ?? 0)
            + estruturasAtivas.Sum(item => item.NumeroEstimadoFieis ?? 0);

        if (membrosEstimadosGeral <= 0)
        {
            membrosEstimadosGeral = pessoas.Count;
        }

        var generoGeral = Genero(pessoas);
        var faixasGeral = Faixas(pessoas, hoje);

        var resumoGeral = new ResumoEstatisticaDto(
            comunidadesAtivas.Count,
            estruturasAtivas.Count,
            pessoas.Count,
            membrosEstimadosGeral,
            generoGeral.Masculino,
            generoGeral.Feminino,
            generoGeral.Outros,
            faixasGeral.A0A17,
            faixasGeral.A18A35,
            faixasGeral.A36A59,
            faixasGeral.A60Mais);

        var provincias = comunidades.Select(item => NomeProvincia(item.Municipio))
            .Concat(estruturas.Select(item => NomeProvincia(item.Municipio)))
            .Concat(pessoas.Select(item => NomeProvincia(item.Comunidade.Municipio)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(item => item)
            .ToList();

        var porProvincia = new List<EstatisticaPorProvinciaDto>();
        foreach (var provincia in provincias)
        {
            var comunidadesProv = comunidadesAtivas.Where(item => NomeProvincia(item.Municipio) == provincia).ToList();
            var estruturasProv = estruturasAtivas.Where(item => NomeProvincia(item.Municipio) == provincia).ToList();
            var pessoasProv = pessoas.Where(item => NomeProvincia(item.Comunidade.Municipio) == provincia).ToList();

            var membrosProv = comunidadesProv.Sum(item => item.NumeroEstimadoFieis ?? 0)
                + estruturasProv.Sum(item => item.NumeroEstimadoFieis ?? 0);
            if (membrosProv <= 0) membrosProv = pessoasProv.Count;

            var genero = Genero(pessoasProv);
            var faixas = Faixas(pessoasProv, hoje);

            porProvincia.Add(new EstatisticaPorProvinciaDto(
                provincia,
                comunidadesProv.Count,
                estruturasProv.Count,
                pessoasProv.Count,
                membrosProv,
                genero.Masculino,
                genero.Feminino,
                genero.Outros,
                faixas.A0A17,
                faixas.A18A35,
                faixas.A36A59,
                faixas.A60Mais));
        }

        var municipios = comunidades.Select(item => (Provincia: NomeProvincia(item.Municipio), Municipio: NomeMunicipio(item.Municipio)))
            .Concat(estruturas.Select(item => (Provincia: NomeProvincia(item.Municipio), Municipio: NomeMunicipio(item.Municipio))))
            .Concat(pessoas.Select(item => (Provincia: NomeProvincia(item.Comunidade.Municipio), Municipio: NomeMunicipio(item.Comunidade.Municipio))))
            .Distinct()
            .OrderBy(item => item.Provincia)
            .ThenBy(item => item.Municipio)
            .ToList();

        var porProvinciaMunicipio = new List<EstatisticaPorProvinciaMunicipioDto>();
        foreach (var item in municipios)
        {
            var comunidadesMun = comunidadesAtivas.Where(valor => NomeProvincia(valor.Municipio) == item.Provincia && NomeMunicipio(valor.Municipio) == item.Municipio).ToList();
            var estruturasMun = estruturasAtivas.Where(valor => NomeProvincia(valor.Municipio) == item.Provincia && NomeMunicipio(valor.Municipio) == item.Municipio).ToList();
            var pessoasMun = pessoas.Where(valor => NomeProvincia(valor.Comunidade.Municipio) == item.Provincia && NomeMunicipio(valor.Comunidade.Municipio) == item.Municipio).ToList();

            var membrosMun = comunidadesMun.Sum(valor => valor.NumeroEstimadoFieis ?? 0)
                + estruturasMun.Sum(valor => valor.NumeroEstimadoFieis ?? 0);
            if (membrosMun <= 0) membrosMun = pessoasMun.Count;

            var genero = Genero(pessoasMun);
            var faixas = Faixas(pessoasMun, hoje);

            porProvinciaMunicipio.Add(new EstatisticaPorProvinciaMunicipioDto(
                item.Provincia,
                item.Municipio,
                comunidadesMun.Count,
                estruturasMun.Count,
                pessoasMun.Count,
                membrosMun,
                genero.Masculino,
                genero.Feminino,
                genero.Outros,
                faixas.A0A17,
                faixas.A18A35,
                faixas.A36A59,
                faixas.A60Mais));
        }

        var rankingEstruturasPorProvincia = porProvincia
            .OrderByDescending(item => item.Estruturas)
            .ThenBy(item => item.Provincia)
            .Select((item, index) => new RankingProvinciaDto(index + 1, item.Provincia, item.Estruturas))
            .ToList();

        var rankingMembrosPorMunicipio = porProvinciaMunicipio
            .OrderByDescending(item => item.MembrosEstimados)
            .ThenBy(item => item.Provincia)
            .ThenBy(item => item.Municipio)
            .Take(12)
            .Select((item, index) => new RankingMunicipioMembrosDto(index + 1, item.Municipio, item.Provincia, item.MembrosEstimados))
            .ToList();

        var rankingEstruturasPorMunicipio = porProvinciaMunicipio
            .OrderByDescending(item => item.Estruturas)
            .ThenBy(item => item.Provincia)
            .ThenBy(item => item.Municipio)
            .Take(12)
            .Select((item, index) => new RankingMunicipioEstruturasDto(index + 1, item.Municipio, item.Provincia, item.Estruturas))
            .ToList();

        return new EstatisticaConsolidadaSnapshotDto(
            resumoGeral,
            porProvincia,
            porProvinciaMunicipio,
            rankingEstruturasPorProvincia,
            rankingMembrosPorMunicipio,
            rankingEstruturasPorMunicipio);
    }

    private async Task<List<CaixaRelatorioDto>> ObterRelatorioCaixaAsync(
        int? comunidadeId,
        DateOnly data,
        CancellationToken cancellationToken)
    {
        var inicio = ConverterInicioDiaLocalParaUtc(data);
        var fim = ConverterInicioDiaLocalParaUtc(data.AddDays(1));
        var movimentos = await (
            from transacao in _dbContext.TransacoesFinanceiras.AsNoTracking()
            join tipo in _dbContext.TiposTransacaos.AsNoTracking()
                on transacao.TipoTransacaoId equals tipo.Id
            join forma in _dbContext.FormasPagamentos.AsNoTracking()
                on transacao.FormaPagamentoId equals forma.Id
            where transacao.DataRegisto >= inicio && transacao.DataRegisto < fim
            select new
            {
                transacao.ComunidadeId,
                transacao.Valor,
                TipoCodigo = tipo.Codigo,
                TipoNome = tipo.Nome,
                FormaPagamento = forma.Nome
            })
            .Where(item => comunidadeId == null || item.ComunidadeId == comunidadeId)
            .ToListAsync(cancellationToken);

        var hoje = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
        var dividas = _dbContext.CotasMensaisComunidades
            .AsNoTracking()
            .Where(item => item.DataVencimento < hoje && item.ValorPago < item.ValorObrigatorio);
        if (comunidadeId.HasValue)
        {
            dividas = dividas.Where(item => item.ComunidadeId == comunidadeId.Value);
        }

        var resumoDividas = await dividas
            .GroupBy(_ => 1)
            .Select(grupo => new
            {
                Quantidade = grupo.Count(),
                Total = grupo.Sum(item => item.ValorObrigatorio - item.ValorPago)
            })
            .SingleOrDefaultAsync(cancellationToken);

        var resultado = new List<CaixaRelatorioDto>
        {
            new("Resumo do dia", "Total de entradas", movimentos.Count, movimentos.Sum(item => item.Valor)),
            new("Resumo do dia", "Cotas recebidas", movimentos.Count(item => item.TipoCodigo == "COTA_MENSAL"), movimentos.Where(item => item.TipoCodigo == "COTA_MENSAL").Sum(item => item.Valor)),
            new("Resumo do dia", "Taxas documentais", movimentos.Count(item => item.TipoCodigo == "TAXA_DOCUMENTO"), movimentos.Where(item => item.TipoCodigo == "TAXA_DOCUMENTO").Sum(item => item.Valor)),
            new("Dívidas", "Cotas vencidas em dívida", resumoDividas?.Quantidade ?? 0, resumoDividas?.Total ?? 0),
        };

        resultado.AddRange(movimentos
            .GroupBy(item => item.TipoNome)
            .Select(grupo => new CaixaRelatorioDto("Por tipo de transação", grupo.Key, grupo.Count(), grupo.Sum(item => item.Valor))));

        resultado.AddRange(movimentos
            .GroupBy(item => item.FormaPagamento)
            .Select(grupo => new CaixaRelatorioDto("Por forma de pagamento", grupo.Key, grupo.Count(), grupo.Sum(item => item.Valor))));

        return resultado;
    }

    private async Task<List<MovimentoCaixaRelatorioDto>> ObterRelatorioMovimentosAsync(
        int? comunidadeId,
        DateTime de,
        DateTime ate,
        CancellationToken cancellationToken)
    {
        if (ate < de)
        {
            throw new ArgumentException("A data final não pode ser anterior à data inicial.");
        }

        var inicio = ObterInicioConsultaFinanceira(de);
        var fim = ObterLimiteExclusivoFinanceiro(ate);
        var query =
            from transacao in _dbContext.TransacoesFinanceiras.AsNoTracking()
            join tipo in _dbContext.TiposTransacaos.AsNoTracking()
                on transacao.TipoTransacaoId equals tipo.Id
            join forma in _dbContext.FormasPagamentos.AsNoTracking()
                on transacao.FormaPagamentoId equals forma.Id
            join comunidade in _dbContext.Comunidades.AsNoTracking()
                on transacao.ComunidadeId equals comunidade.Id
            join utilizador in _dbContext.Users.AsNoTracking()
                on transacao.UtilizadorId equals utilizador.Id
            where transacao.DataRegisto >= inicio && transacao.DataRegisto < fim
            select new
            {
                Transacao = transacao,
                Comunidade = comunidade.Nome,
                Tipo = tipo.Nome,
                Forma = forma.Nome,
                Operador = utilizador.Name
            };

        if (comunidadeId.HasValue)
        {
            query = query.Where(item => item.Transacao.ComunidadeId == comunidadeId.Value);
        }

        return await query
            .OrderByDescending(item => item.Transacao.DataRegisto)
            .ThenByDescending(item => item.Transacao.Id)
            .Select(item => new MovimentoCaixaRelatorioDto(
                item.Transacao.Id,
                item.Comunidade,
                item.Tipo,
                item.Forma,
                item.Operador,
                item.Transacao.DataRegisto,
                item.Transacao.Valor,
                item.Transacao.Descricao))
            .ToListAsync(cancellationToken);
    }

    private async Task<List<DividaCotaRelatorioDto>> ObterRelatorioDividasAsync(
        int? comunidadeId,
        int ano,
        string status,
        CancellationToken cancellationToken)
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
        var query = _dbContext.CotasMensaisComunidades
            .Include(item => item.Comunidade)
            .AsNoTracking()
            .Where(item => item.Ano == ano);

        if (comunidadeId.HasValue)
        {
            query = query.Where(item => item.ComunidadeId == comunidadeId.Value);
        }

        var statusNormalizado = Normalizar(status).Replace("_", string.Empty);
        query = statusNormalizado switch
        {
            "DIVIDA" => query.Where(item => item.DataVencimento < hoje && item.ValorPago < item.ValorObrigatorio),
            "EMABERTO" => query.Where(item => item.ValorPago < item.ValorObrigatorio),
            "PAGO" or "PARCIAL" or "PENDENTE" => query.Where(item => item.StatusPagamento == statusNormalizado),
            _ => query
        };

        return await query
            .OrderBy(item => item.Comunidade.Nome)
            .ThenBy(item => item.Ano)
            .ThenBy(item => item.Mes)
            .Select(item => new DividaCotaRelatorioDto(
                item.Id,
                item.Comunidade.Nome,
                item.Mes,
                item.Ano,
                item.DataVencimento,
                item.ValorObrigatorio,
                item.ValorPago,
                item.ValorObrigatorio - item.ValorPago,
                item.StatusPagamento,
                item.NumeroFatura,
                item.NumeroRecibo,
                item.DataPagamento,
                item.DataVencimento < hoje && item.ValorPago < item.ValorObrigatorio))
            .ToListAsync(cancellationToken);
    }

    private async Task<List<BalanceteFinanceiroRelatorioDto>> ObterRelatorioBalanceteAsync(
        int? comunidadeId,
        int ano,
        CancellationToken cancellationToken)
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
        var comunidades = _dbContext.Comunidades.AsNoTracking();
        if (comunidadeId.HasValue)
        {
            comunidades = comunidades.Where(item => item.Id == comunidadeId.Value);
        }

        var comunidadesBase = await comunidades
            .OrderBy(item => item.Nome)
            .Select(item => new { item.Id, item.Nome })
            .ToListAsync(cancellationToken);

        var cotasPorComunidade = await _dbContext.CotasMensaisComunidades
            .AsNoTracking()
            .Where(item => item.Ano == ano && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .GroupBy(item => item.ComunidadeId)
            .Select(grupo => new
            {
                ComunidadeId = grupo.Key,
                TotalPago = grupo.Sum(item => item.ValorPago),
                TotalDivida = grupo.Sum(item => item.DataVencimento < hoje && item.ValorObrigatorio > item.ValorPago
                    ? item.ValorObrigatorio - item.ValorPago
                    : 0)
            })
            .ToDictionaryAsync(item => item.ComunidadeId, cancellationToken);

        var inicioAno = new DateTime(ano, 1, 1);
        var inicioAnoSeguinte = inicioAno.AddYears(1);
        var taxasPorComunidade = await (
            from transacao in _dbContext.TransacoesFinanceiras.AsNoTracking()
            join tipo in _dbContext.TiposTransacaos.AsNoTracking()
                on transacao.TipoTransacaoId equals tipo.Id
            where tipo.Codigo == "TAXA_DOCUMENTO"
                && transacao.DataRegisto >= inicioAno
                && transacao.DataRegisto < inicioAnoSeguinte
                && (comunidadeId == null || transacao.ComunidadeId == comunidadeId)
            group transacao by transacao.ComunidadeId into grupo
            select new
            {
                ComunidadeId = grupo.Key,
                TotalTaxas = grupo.Sum(item => item.Valor)
            })
            .ToDictionaryAsync(item => item.ComunidadeId, cancellationToken);

        return comunidadesBase.Select(comunidade =>
            {
                cotasPorComunidade.TryGetValue(comunidade.Id, out var cotas);
                taxasPorComunidade.TryGetValue(comunidade.Id, out var taxas);
                var totalPagoCotas = cotas?.TotalPago ?? 0;
                var totalDividaCotas = cotas?.TotalDivida ?? 0;
                var totalTaxas = taxas?.TotalTaxas ?? 0;

                return new BalanceteFinanceiroRelatorioDto(
                    comunidade.Nome,
                    totalPagoCotas,
                    totalDividaCotas,
                    totalTaxas,
                    totalPagoCotas + totalTaxas);
            })
            .ToList();
    }

    private static byte[] GerarPdfEstatisticoConsolidado(EstatisticaConsolidadaSnapshotDto dados)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var cultura = CultureInfo.GetCultureInfo("pt-PT");
        string Numero(int valor) => valor.ToString("N0", cultura);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
                page.DefaultTextStyle(text => text.FontSize(8).FontFamily("Arial"));

                page.Header().Column(header =>
                {
                    header.Item().Text("I.R.E.U.A - Igreja de Reavivamento Espiritual Unida de Angola")
                        .FontSize(11)
                        .Bold()
                        .FontColor(Colors.Blue.Darken3);
                    header.Item().Text("Relatório Estatístico Consolidado - Organizado por província e município")
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken2);
                    header.Item().PaddingTop(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().Column(content =>
                {
                    content.Spacing(8);

                    content.Item().Text("1. Resumo geral").FontSize(12).Bold().FontColor(Colors.Blue.Darken3);
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        foreach (var titulo in new[] { "Comunidades", "Estruturas", "Servos cadastrados", "Membros estimados" })
                        {
                            table.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(titulo).FontColor(Colors.White).Bold().AlignCenter();
                        }

                        table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(Numero(dados.ResumoGeral.Comunidades)).Bold().AlignCenter();
                        table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(Numero(dados.ResumoGeral.Estruturas)).Bold().AlignCenter();
                        table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(Numero(dados.ResumoGeral.Servos)).Bold().AlignCenter();
                        table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(Numero(dados.ResumoGeral.MembrosEstimados)).Bold().AlignCenter();
                    });

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn();
                        });

                        table.Cell().Background(Colors.Blue.Darken3).Padding(4).Text("Indicador").FontColor(Colors.White).Bold();
                        table.Cell().Background(Colors.Blue.Darken3).Padding(4).Text("Total").FontColor(Colors.White).Bold().AlignCenter();

                        void Linha(string indicador, int total)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(indicador);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(Numero(total)).AlignCenter();
                        }

                        Linha("Masculino", dados.ResumoGeral.Masculino);
                        Linha("Feminino", dados.ResumoGeral.Feminino);
                        Linha("Outros", dados.ResumoGeral.Outros);
                        Linha("0-17 anos", dados.ResumoGeral.Faixa0A17);
                        Linha("18-35 anos", dados.ResumoGeral.Faixa18A35);
                        Linha("36-59 anos", dados.ResumoGeral.Faixa36A59);
                        Linha("60+ anos", dados.ResumoGeral.Faixa60Mais);
                    });

                    content.Item().Text("Observação: os dados de género e faixa etária referem-se aos servos cadastrados no sistema, não ao total estimado de membros.")
                        .Italic().FontColor(Colors.Grey.Darken2);

                    content.Item().Text("2. Estatística agrupada por província").FontSize(12).Bold().FontColor(Colors.Blue.Darken3);
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        foreach (var titulo in new[] { "Província", "Comunidades", "Estruturas", "Servos", "Membros estimados" })
                        {
                            table.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(titulo).FontColor(Colors.White).Bold();
                        }

                        foreach (var item in dados.PorProvincia)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(item.Provincia);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.Comunidades)).AlignCenter();
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.Estruturas)).AlignCenter();
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.Servos)).AlignCenter();
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.MembrosEstimados)).AlignCenter();
                        }

                        table.Cell().Background(Colors.Blue.Lighten4).Padding(4).Text("TOTAL GERAL").Bold();
                        table.Cell().Background(Colors.Blue.Lighten4).Padding(4).Text(Numero(dados.ResumoGeral.Comunidades)).Bold().AlignCenter();
                        table.Cell().Background(Colors.Blue.Lighten4).Padding(4).Text(Numero(dados.ResumoGeral.Estruturas)).Bold().AlignCenter();
                        table.Cell().Background(Colors.Blue.Lighten4).Padding(4).Text(Numero(dados.ResumoGeral.Servos)).Bold().AlignCenter();
                        table.Cell().Background(Colors.Blue.Lighten4).Padding(4).Text(Numero(dados.ResumoGeral.MembrosEstimados)).Bold().AlignCenter();
                    });

                    content.Item().Text("3. Detalhe por província e município").FontSize(12).Bold().FontColor(Colors.Blue.Darken3);
                    foreach (var grupo in dados.PorProvinciaMunicipio.GroupBy(item => item.Provincia).OrderBy(item => item.Key))
                    {
                        var subtotalComunidades = grupo.Sum(item => item.Comunidades);
                        var subtotalEstruturas = grupo.Sum(item => item.Estruturas);
                        var subtotalServos = grupo.Sum(item => item.Servos);
                        var subtotalMembros = grupo.Sum(item => item.MembrosEstimados);

                        content.Item().PaddingTop(4).Text($"Província de {grupo.Key}").Bold().FontSize(10).FontColor(Colors.Blue.Darken2);
                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            foreach (var titulo in new[] { "Município", "Comunidades", "Estruturas", "Servos", "Membros estimados" })
                            {
                                table.Cell().Background(Colors.Blue.Darken3).Padding(3).Text(titulo).FontColor(Colors.White).Bold();
                            }

                            foreach (var item in grupo.OrderBy(item => item.Municipio))
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(item.Municipio);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.Comunidades)).AlignCenter();
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.Estruturas)).AlignCenter();
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.Servos)).AlignCenter();
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.MembrosEstimados)).AlignCenter();
                            }

                            table.Cell().Background(Colors.Blue.Lighten4).Padding(3).Text($"SUBTOTAL {grupo.Key.ToUpperInvariant()}").Bold();
                            table.Cell().Background(Colors.Blue.Lighten4).Padding(3).Text(Numero(subtotalComunidades)).Bold().AlignCenter();
                            table.Cell().Background(Colors.Blue.Lighten4).Padding(3).Text(Numero(subtotalEstruturas)).Bold().AlignCenter();
                            table.Cell().Background(Colors.Blue.Lighten4).Padding(3).Text(Numero(subtotalServos)).Bold().AlignCenter();
                            table.Cell().Background(Colors.Blue.Lighten4).Padding(3).Text(Numero(subtotalMembros)).Bold().AlignCenter();
                        });
                    }

                    content.Item().Text("4. Rankings estatísticos").FontSize(12).Bold().FontColor(Colors.Blue.Darken3);
                    content.Item().Text("Estruturas por província").Bold();
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn(2);
                            columns.RelativeColumn();
                        });

                        foreach (var titulo in new[] { "Posição", "Província", "Estruturas" })
                        {
                            table.Cell().Background(Colors.Blue.Darken3).Padding(3).Text(titulo).FontColor(Colors.White).Bold();
                        }

                        foreach (var item in dados.RankingEstruturasPorProvincia)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text($"{item.Posicao}.º").AlignCenter();
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(item.Provincia);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.Estruturas)).AlignCenter();
                        }
                    });

                    content.Item().Text("Membros estimados por município").Bold();
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn();
                        });

                        foreach (var titulo in new[] { "Posição", "Município", "Província", "Membros estimados" })
                        {
                            table.Cell().Background(Colors.Blue.Darken3).Padding(3).Text(titulo).FontColor(Colors.White).Bold();
                        }

                        foreach (var item in dados.RankingMembrosPorMunicipio)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text($"{item.Posicao}.º").AlignCenter();
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(item.Municipio);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(item.Provincia);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.MembrosEstimados)).AlignCenter();
                        }
                    });

                    content.Item().Text("Estruturas por município").Bold();
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn();
                        });

                        foreach (var titulo in new[] { "Posição", "Município", "Província", "Estruturas" })
                        {
                            table.Cell().Background(Colors.Blue.Darken3).Padding(3).Text(titulo).FontColor(Colors.White).Bold();
                        }

                        foreach (var item in dados.RankingEstruturasPorMunicipio)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text($"{item.Posicao}.º").AlignCenter();
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(item.Municipio);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(item.Provincia);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(3).Text(Numero(item.Estruturas)).AlignCenter();
                        }
                    });

                    content.Item().Text("5. Observações e conclusão").FontSize(12).Bold().FontColor(Colors.Blue.Darken3);
                    content.Item().Text("- O total de membros/fiéis deve ser tratado como estimativa institucional.");
                    content.Item().Text("- Os servos representam as pessoas cadastradas de forma individual no sistema.");
                    content.Item().Text("- Províncias e municípios com estruturas sem membros estimados devem ser revisados pela liderança.");
                    content.Item().Text("- Recomenda-se padronizar os nomes de províncias e municípios para melhorar a consistência dos dados.");
                });

                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text($"Relatório Estatístico Consolidado - Organizado por província e município").FontSize(8).FontColor(Colors.Grey.Darken1);
                    row.AutoItem().Text(text =>
                    {
                        text.Span("Página ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.Span(" de ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdfComunidades(IReadOnlyList<ComunidadeRelatorioDto> linhas)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(text => text.FontFamily("Arial").FontSize(8));

                page.Header().Column(header =>
                {
                    header.Item().Text("I.R.E.U.A - Igreja de Reavivamento Espiritual Unida de Angola")
                        .FontSize(11).Bold().FontColor(Colors.Blue.Darken3);
                    header.Item().Text("Relatório de Comunidades").FontSize(13).Bold();
                    header.Item().PaddingTop(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(50);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(3);
                        columns.ConstantColumn(80);
                        columns.ConstantColumn(70);
                    });

                    foreach (var titulo in new[] { "Ordem", "Comunidade", "Líder", "Nº estrutura", "Estado" })
                    {
                        table.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(titulo).FontColor(Colors.White).Bold();
                    }

                    if (linhas.Count == 0)
                    {
                        table.Cell().ColumnSpan(5).Padding(8).AlignCenter().Text("Nenhum registo encontrado.");
                    }

                    foreach (var item in linhas)
                    {
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).AlignCenter().Text(item.Ordem.ToString(CultureInfo.InvariantCulture));
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Comunidade);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Column(col =>
                        {
                            col.Spacing(1);
                            col.Item().Text(item.LiderNome).Bold().FontSize(9);
                            col.Item().Text(item.LiderContacto).FontSize(8);
                            col.Item().Text(item.LiderEndereco).FontSize(8);
                        });
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).AlignCenter().Text(item.TotalEstruturas.ToString("N0"));
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).AlignCenter().Text(item.Estado);
                    }
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Página ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.Span(" de ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdfComunidadesEstruturas(string comunidade, IReadOnlyList<ComunidadeComEstruturaRelatorioDto> linhas)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(text => text.FontFamily("Arial").FontSize(8));

                page.Header().Column(header =>
                {
                    header.Item().Text("I.R.E.U.A - Igreja de Reavivamento Espiritual Unida de Angola")
                        .FontSize(11).Bold().FontColor(Colors.Blue.Darken3);
                    header.Item().Text("Relatório Comunidade Estrutura").FontSize(13).Bold();
                    header.Item().Text($"Comunidade: {comunidade}").FontSize(9).FontColor(Colors.Grey.Darken2);
                    header.Item().PaddingTop(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(50);
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn(4);
                        columns.RelativeColumn(4);
                    });

                    foreach (var titulo in new[] { "Ordem", "Tipo estrutura", "Estrutura", "Líder" })
                    {
                        table.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(titulo).FontColor(Colors.White).Bold();
                    }

                    if (linhas.Count == 0)
                    {
                        table.Cell().ColumnSpan(4).Padding(8).AlignCenter().Text("Nenhum registo encontrado.");
                    }

                    foreach (var item in linhas)
                    {
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).AlignCenter().Text(item.Ordem.ToString(CultureInfo.InvariantCulture));
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.TipoEstrutura);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Estrutura).FontSize(7);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Column(col =>
                        {
                            col.Spacing(1);
                            col.Item().Text(item.LiderNome).Bold().FontSize(9);
                            col.Item().Text(item.LiderContacto).FontSize(8);
                            col.Item().Text(item.LiderEndereco).FontSize(8);
                        });
                    }
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Página ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.Span(" de ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdfEstruturasInternas(IReadOnlyList<EstruturaInternaRelatorioDto> linhas)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(text => text.FontFamily("Arial").FontSize(8));

                page.Header().Column(header =>
                {
                    header.Item().Text("I.R.E.U.A - Igreja de Reavivamento Espiritual Unida de Angola")
                        .FontSize(11).Bold().FontColor(Colors.Blue.Darken3);
                    header.Item().Text("Relatório de Estrutura Interna").FontSize(13).Bold();
                    header.Item().PaddingTop(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(50);
                        columns.RelativeColumn(2);
                        columns.ConstantColumn(90);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(3);
                        columns.ConstantColumn(70);
                    });

                    foreach (var titulo in new[] { "Ordem", "Tipo", "Credencial", "Nome", "Comunidade", "Responsável", "Estado" })
                    {
                        table.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(titulo).FontColor(Colors.White).Bold();
                    }

                    if (linhas.Count == 0)
                    {
                        table.Cell().ColumnSpan(7).Padding(8).AlignCenter().Text("Nenhum registo encontrado.");
                    }

                    foreach (var item in linhas)
                    {
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).AlignCenter().Text(item.Ordem.ToString(CultureInfo.InvariantCulture));
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Tipo);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Credencial ?? "-");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Nome);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Comunidade);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Column(col =>
                        {
                            col.Spacing(1);
                            col.Item().Text(item.ResponsavelNome).Bold().FontSize(9);
                            col.Item().Text(item.ResponsavelContacto).FontSize(8);
                            col.Item().Text(item.ResponsavelEndereco).FontSize(8);
                        });
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).AlignCenter().Text(item.Estado);
                    }
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Página ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.Span(" de ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdfResponsaveis(IReadOnlyList<ResponsavelRelatorioDto> linhas)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
                page.DefaultTextStyle(text => text.FontFamily("Arial").FontSize(8));

                page.Header().Column(header =>
                {
                    header.Item().Text("I.R.E.U.A - Igreja de Reavivamento Espiritual Unida de Angola")
                        .FontSize(11).Bold().FontColor(Colors.Blue.Darken3);
                    header.Item().Text("Relatório de Responsáveis").FontSize(13).Bold();
                    header.Item().Text("Agrupado por província, município e comunidade.")
                        .FontSize(9).FontColor(Colors.Grey.Darken2);
                    header.Item().PaddingTop(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(10).Column(column =>
                {
                    if (linhas.Count == 0)
                    {
                        column.Item().Text("Nenhum registo encontrado.");
                        return;
                    }

                    foreach (var provincia in linhas.GroupBy(item => item.Provincia))
                    {
                        column.Item().PaddingTop(4).Text(provincia.Key).Bold().FontSize(12).FontColor(Colors.Blue.Darken3);

                        foreach (var municipio in provincia.GroupBy(item => item.Municipio))
                        {
                            column.Item().PaddingLeft(12).PaddingTop(6).Text(municipio.Key).Bold().FontSize(10);

                            foreach (var comunidade in municipio.GroupBy(item => item.Comunidade))
                            {
                                column.Item().PaddingLeft(24).PaddingTop(5).Text(comunidade.Key).Bold().FontSize(9).FontColor(Colors.Grey.Darken3);

                                column.Item().PaddingLeft(32).PaddingTop(3).Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(2.5f);
                                        columns.RelativeColumn(2);
                                    });

                                    foreach (var titulo in new[] { "Responsável", "Nome estrutura" })
                                    {
                                        table.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(titulo).Bold().FontColor(Colors.White);
                                    }

                                    foreach (var item in comunidade)
                                    {
                                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Column(col =>
                                        {
                                            col.Spacing(1);
                                            col.Item().Text(ValorPdf(item.ResponsavelNome)).Bold().FontSize(8);
                                            col.Item().Text(ValorPdf(item.ResponsavelContacto)).FontSize(7);
                                            col.Item().Text(ValorPdf(item.ResponsavelEndereco)).FontSize(7);
                                        });
                                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(ValorPdf(item.Estrutura)).FontSize(7);
                                    }
                                });
                            }
                        }
                    }
                });

                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text($"Gerado em {DateTime.UtcNow.AddHours(1):dd/MM/yyyy HH:mm}")
                        .FontSize(8).FontColor(Colors.Grey.Darken1);
                    row.AutoItem().Text(text =>
                    {
                        text.Span("Página ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.Span(" de ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdf<T>(
        string titulo,
        string subtitulo,
        IReadOnlyList<T> linhas,
        IReadOnlyList<PdfColumn<T>> colunas)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(text => text.FontSize(8).FontFamily("Arial"));

                page.Header().Column(column =>
                {
                    column.Item().Text("I.R.E.U.A - Igreja de Reavivamento Espiritual Unida de Angola")
                        .FontSize(13)
                        .Bold()
                        .FontColor(Colors.Blue.Darken3);
                    column.Item().Text(titulo).FontSize(16).Bold();
                    column.Item().Text(subtitulo).FontSize(9).FontColor(Colors.Grey.Darken2);
                    column.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        foreach (var _ in colunas)
                        {
                            columns.RelativeColumn();
                        }
                    });

                    table.Header(header =>
                    {
                        foreach (var coluna in colunas)
                        {
                            header.Cell()
                                .Background(Colors.Blue.Darken3)
                                .Padding(4)
                                .Text(coluna.Titulo)
                                .FontSize(7)
                                .Bold()
                                .FontColor(Colors.White);
                        }
                    });

                    if (linhas.Count == 0)
                    {
                        table.Cell()
                            .ColumnSpan((uint)colunas.Count)
                            .BorderBottom(1)
                            .BorderColor(Colors.Grey.Lighten2)
                            .Padding(8)
                            .AlignCenter()
                            .Text("Nenhum registo encontrado.")
                            .FontSize(9)
                            .FontColor(Colors.Grey.Darken2);
                    }

                    foreach (var linha in linhas)
                    {
                        foreach (var coluna in colunas)
                        {
                            table.Cell()
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten3)
                                .Padding(4)
                                .Text(ValorPdf(coluna.Valor(linha)))
                                .FontSize(7);
                        }
                    }
                });

                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text($"Gerado em {DateTime.UtcNow.AddHours(1):dd/MM/yyyy HH:mm}").FontSize(8).FontColor(Colors.Grey.Darken1);
                    row.AutoItem().Text(text =>
                    {
                        text.Span("Pagina ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.Span(" de ").FontSize(8).FontColor(Colors.Grey.Darken1);
                        text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                });
            });
        }).GeneratePdf();
    }

    private static string ValorPdf(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? "-" : valor.Trim();
    }

    private static void ConfigurarPaginaInar(PageDescriptor page)
    {
        page.Size(PageSizes.A4.Landscape());
        page.Margin(26);
        page.DefaultTextStyle(text => text.FontFamily("Arial").FontSize(7).FontColor(Colors.Black));
    }

    private static void CabecalhoInar(ColumnDescriptor content, string titulo, string subtitulo)
    {
        content.Spacing(6);
        content.Item().AlignCenter().Text("I.R.E.U.A - Igreja de Reavivamento Espiritual Unida de Angola").Bold().FontSize(8);
        content.Item().AlignCenter().Text(titulo).Bold().FontSize(11);
        if (!string.IsNullOrWhiteSpace(subtitulo))
        {
            content.Item().AlignCenter().Text(subtitulo).Italic().FontSize(8);
        }
    }

    private static void RodapeInar(ColumnDescriptor content)
    {
        content.Item().PaddingTop(18).Row(row =>
        {
            row.RelativeItem().AlignRight().Text($"Data: ________ , ____ de ____________ de {DateTime.UtcNow.AddHours(1):yyyy}").FontSize(8);
            row.ConstantItem(180).AlignCenter().Text("O RESPONSÁVEL").FontSize(8);
        });
    }

    private static void HeaderCell(TableDescriptor table, string text)
    {
        table.Cell()
            .Element(InarHeaderCell)
            .Text(text)
            .Bold()
            .FontSize(7)
            .AlignCenter();
    }

    private static void BodyCell(TableDescriptor table, string? text, bool center = false)
    {
        var descriptor = table.Cell()
            .Element(InarBodyCell)
            .Text(string.IsNullOrWhiteSpace(text) ? string.Empty : text.Trim())
            .FontSize(6.4f);

        if (center)
        {
            descriptor.AlignCenter();
        }
    }

    private static IContainer InarHeaderCell(IContainer container)
    {
        return container
            .Border(0.75f)
            .BorderColor(Colors.Black)
            .MinHeight(46)
            .Padding(2)
            .AlignMiddle();
    }

    private static IContainer InarBodyCell(IContainer container)
    {
        return container
            .Border(0.75f)
            .BorderColor(Colors.Black)
            .MinHeight(20)
            .Padding(2)
            .AlignMiddle();
    }

    private static List<T?> PreencherLinhas<T>(IReadOnlyList<T> linhas, int minimo) where T : class
    {
        var resultado = linhas.Cast<T?>().ToList();
        while (resultado.Count < minimo)
        {
            resultado.Add(null);
        }

        return resultado;
    }

    private static (string Provincia, string Municipio) PartesEndereco(string? endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco)) return (string.Empty, string.Empty);

        var partes = endereco
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        return (
            partes.Length > 0 ? partes[0] : string.Empty,
            partes.Length > 1 ? partes[1] : string.Empty);
    }

    private static string ExtrairDesignacaoLugar(string localizacao)
    {
        if (string.IsNullOrWhiteSpace(localizacao)) return string.Empty;

        var partes = localizacao.Split(" - ", StringSplitOptions.TrimEntries);
        return partes.Length > 0 ? partes[0] : localizacao;
    }

    private static string ExtrairContactoLugar(string localizacao)
    {
        if (string.IsNullOrWhiteSpace(localizacao)) return string.Empty;

        var partes = localizacao.Split(" - ", StringSplitOptions.TrimEntries);
        return partes.Length > 1 ? partes[^1] : string.Empty;
    }

    private static string NumeroOuVazio(int valor)
    {
        return valor <= 0 ? string.Empty : valor.ToString("N0", CultureInfo.GetCultureInfo("pt-PT"));
    }

    private static string NumeroOuVazio(int? valor)
    {
        return valor is > 0 ? valor.Value.ToString("N0", CultureInfo.GetCultureInfo("pt-PT")) : string.Empty;
    }

    private static string AbreviarGenero(string? genero)
    {
        var normalizado = Normalizar(genero);
        if (normalizado.Contains("MASC")) return "M";
        if (normalizado.Contains("FEM")) return "F";
        return string.Empty;
    }

    private static bool EhMinistroCulto(Pessoa pessoa)
    {
        var tipo = Normalizar(pessoa.TipoPessoa.Nome);
        var funcao = Normalizar(pessoa.Funcao?.Nome);
        return tipo.Contains("MINISTRO")
            || tipo.Contains("PASTOR")
            || tipo.Contains("SERVO")
            || funcao.Contains("PASTOR")
            || funcao.Contains("PRESBIT")
            || funcao.Contains("BISPO")
            || funcao.Contains("DIAC")
            || funcao.Contains("MINISTRO")
            || funcao.Contains("EVANGELISTA")
            || funcao.Contains("MISSIONARIO")
            || funcao.Contains("APOSTOLO");
    }

    private static string Normalizar(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return string.Empty;

        var decomposed = valor.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);

        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
    }

    private static string ObterFormacaoReligiosa(Pessoa pessoa)
    {
        if (!string.IsNullOrWhiteSpace(pessoa.FormacaoReligiosaCadastro?.Nome))
        {
            return pessoa.FormacaoReligiosaCadastro.Nome.Trim();
        }

        if (!string.IsNullOrWhiteSpace(pessoa.FormacaoReligiosa))
        {
            return pessoa.FormacaoReligiosa.Trim();
        }

        var anexos = pessoa.AnexosMinistros
            .Select(item => item.TipoDocumento.Nome)
            .Where(nome => !string.IsNullOrWhiteSpace(nome))
            .Distinct()
            .ToArray();

        return anexos.Length == 0 ? "Não informado" : string.Join(", ", anexos);
    }

    private static string ObterFormacaoAcademica(Pessoa pessoa)
    {
        if (!string.IsNullOrWhiteSpace(pessoa.FormacaoAcademicaCadastro?.Nome))
        {
            return pessoa.FormacaoAcademicaCadastro.Nome.Trim();
        }

        return string.IsNullOrWhiteSpace(pessoa.FormacaoAcademica)
            ? "Não informado"
            : pessoa.FormacaoAcademica.Trim();
    }

    private static string ObterFaixaEtaria(DateOnly? dataNascimento, DateOnly hoje)
    {
        if (dataNascimento is null) return "Não informado";

        var idade = hoje.Year - dataNascimento.Value.Year;
        if (dataNascimento.Value > hoje.AddYears(-idade)) idade--;

        return idade switch
        {
            <= 17 => "0-17",
            <= 35 => "18-35",
            <= 59 => "36-59",
            _ => "60+"
        };
    }

    private static (DateTime Inicio, DateTime Fim) ObterPeriodoFinanceiro(DateTime? de, DateTime? ate)
    {
        var hoje = DateTime.UtcNow.AddHours(1);
        var inicio = de ?? new DateTime(hoje.Year, hoje.Month, 1);
        var fim = ate ?? hoje.Date;
        return (inicio, fim);
    }

    private static DateTime ObterInicioConsultaFinanceira(DateTime dataInicio)
    {
        return dataInicio.TimeOfDay == TimeSpan.Zero
            ? ConverterInicioDiaLocalParaUtc(DateOnly.FromDateTime(dataInicio))
            : dataInicio;
    }

    private static DateTime ObterLimiteExclusivoFinanceiro(DateTime dataFim)
    {
        return dataFim.TimeOfDay == TimeSpan.Zero
            ? ConverterInicioDiaLocalParaUtc(DateOnly.FromDateTime(dataFim.Date.AddDays(1)))
            : dataFim.AddTicks(1);
    }

    private static DateTime ConverterInicioDiaLocalParaUtc(DateOnly data)
    {
        var local = DateTime.SpecifyKind(data.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
        var fuso = TimeZoneInfo.FindSystemTimeZoneById("Africa/Luanda");
        return TimeZoneInfo.ConvertTimeToUtc(local, fuso);
    }

    private IActionResult AcessoSemComunidade()
    {
        return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "O utilizador não está associado a uma comunidade." });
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

    private sealed record LugarCultoItem(
        string Provincia,
        string Municipio,
        string Nome,
        string Bairro,
        string? Rua,
        string Contacto,
        string LiderNome,
        int? NumeroHomens,
        int? NumeroMulheres,
        int? NumeroJovens,
        int? NumeroCriancas);

    private sealed record PdfColumn<T>(string Titulo, Func<T, string?> Valor);
}

public sealed record EstruturaInternaRelatorioDto(
    int Ordem,
    string Tipo,
    string? Credencial,
    string Nome,
    string Comunidade,
    string ResponsavelNome,
    string ResponsavelContacto,
    string ResponsavelEndereco,
    string ResponsavelResumo,
    string Estado);

public sealed record ComunidadeRelatorioDto(
    int Ordem,
    string Comunidade,
    string LiderNome,
    string LiderContacto,
    string LiderEndereco,
    string LiderResumo,
    int TotalEstruturas,
    string Estado);

public sealed record ComunidadeComEstruturaRelatorioDto(
    int Ordem,
    string Comunidade,
    string TipoEstrutura,
    string Estrutura,
    string LiderNome,
    string LiderContacto,
    string LiderEndereco,
    string LiderResumo);

public sealed record LugarCultoRelatorioDto(
    string Provincia,
    string Municipio,
    string Localizacao,
    string LiderNome,
    string LiderContacto,
    int? NumeroHomens,
    int? NumeroMulheres,
    int? NumeroJovens,
    int? NumeroCriancas);

public sealed record MinistroCultoRelatorioDto(
    string Nome,
    string Genero,
    string Funcao,
    string TipoPessoa,
    string FormacaoAcademica,
    string FormacaoReligiosa,
    string Comunidade,
    string? Estrutura,
    string EstruturaInterna);

public sealed record MinistroCultoInarDto(
    int Ordem,
    string Nome,
    string Sexo,
    string TituloReligioso,
    string Categoria,
    string Nacionalidade,
    string Naturalidade,
    string AnoNascimento,
    string Documento,
    string HabilitacoesLiterarias,
    string AnoInicioMinisterio,
    string TempoServico,
    string NivelFormacaoReligiosa);

public sealed record LugarCultoInarDto(
    int Ordem,
    LugarCultoRelatorioDto Lugar);

public sealed record DadosProvinciaInarDto(
    int Ordem,
    string Provincia,
    int TotalLugaresCulto,
    int Ministerios,
    int Comunidades,
    int Congregacoes,
    string RepresentanteNome,
    string RepresentanteSexo,
    string RepresentanteNacionalidade,
    string RepresentanteContacto);

public sealed record FieisRelatorioDto(
    string Genero,
    string FaixaEtaria,
    string Provincia,
    string Municipio,
    string EstruturaInterna,
    string EstruturaNome,
    int NumeroEstimadoFieis);

public sealed record ResponsavelRelatorioDto(
    string Provincia,
    string Municipio,
    string Comunidade,
    string Estrutura,
    string TipoEstrutura,
    string ResponsavelNome,
    string ResponsavelContacto,
    string ResponsavelEndereco,
    string ResponsavelResumo);

public sealed record EstatisticaConsolidadaRelatorioDto(
    int Ordem,
    string Nivel,
    string Provincia,
    string Municipio,
    int ComunidadesAtivas,
    int EstruturasAtivas,
    int Pessoas,
    int FieisEstimados,
    int Masculino,
    int Feminino,
    int OutrosGeneros,
    int Faixa0A17,
    int Faixa18A35,
    int Faixa36A59,
    int Faixa60Mais);

public sealed record ResumoEstatisticaDto(
    int Comunidades,
    int Estruturas,
    int Servos,
    int MembrosEstimados,
    int Masculino,
    int Feminino,
    int Outros,
    int Faixa0A17,
    int Faixa18A35,
    int Faixa36A59,
    int Faixa60Mais);

public sealed record EstatisticaPorProvinciaDto(
    string Provincia,
    int Comunidades,
    int Estruturas,
    int Servos,
    int MembrosEstimados,
    int Masculino,
    int Feminino,
    int Outros,
    int Faixa0A17,
    int Faixa18A35,
    int Faixa36A59,
    int Faixa60Mais);

public sealed record EstatisticaPorProvinciaMunicipioDto(
    string Provincia,
    string Municipio,
    int Comunidades,
    int Estruturas,
    int Servos,
    int MembrosEstimados,
    int Masculino,
    int Feminino,
    int Outros,
    int Faixa0A17,
    int Faixa18A35,
    int Faixa36A59,
    int Faixa60Mais);

public sealed record RankingProvinciaDto(int Posicao, string Provincia, int Estruturas);

public sealed record RankingMunicipioMembrosDto(int Posicao, string Municipio, string Provincia, int MembrosEstimados);

public sealed record RankingMunicipioEstruturasDto(int Posicao, string Municipio, string Provincia, int Estruturas);

public sealed record EstatisticaConsolidadaSnapshotDto(
    ResumoEstatisticaDto ResumoGeral,
    IReadOnlyList<EstatisticaPorProvinciaDto> PorProvincia,
    IReadOnlyList<EstatisticaPorProvinciaMunicipioDto> PorProvinciaMunicipio,
    IReadOnlyList<RankingProvinciaDto> RankingEstruturasPorProvincia,
    IReadOnlyList<RankingMunicipioMembrosDto> RankingMembrosPorMunicipio,
    IReadOnlyList<RankingMunicipioEstruturasDto> RankingEstruturasPorMunicipio);

public sealed record CaixaRelatorioDto(
    string Grupo,
    string Indicador,
    int? Quantidade,
    decimal Valor);

public sealed record MovimentoCaixaRelatorioDto(
    int TransacaoId,
    string Comunidade,
    string TipoTransacao,
    string FormaPagamento,
    string Operador,
    DateTime DataRegisto,
    decimal Valor,
    string Descricao);

public sealed record DividaCotaRelatorioDto(
    int CotaId,
    string Comunidade,
    int Mes,
    int Ano,
    DateOnly DataVencimento,
    decimal ValorObrigatorio,
    decimal ValorPago,
    decimal SaldoEmDivida,
    string StatusPagamento,
    string? NumeroFatura,
    string? NumeroRecibo,
    DateTime? DataPagamento,
    bool Vencida);

public sealed record BalanceteFinanceiroRelatorioDto(
    string Comunidade,
    decimal TotalPagoCotas,
    decimal TotalDividaCotas,
    decimal TotalPagoTaxasDocumentos,
    decimal TotalArrecadadoGeral);
