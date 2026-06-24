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
    public async Task<IActionResult> ObterEstruturasInternas(CancellationToken cancellationToken)
    {
        var escopo = ObterEscopoComunidade();
        if (escopo.SemComunidade) return AcessoSemComunidade();

        return Ok(await ObterEstruturasInternasAsync(escopo.ComunidadeId, cancellationToken));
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
            case "ESTRUTURASINTERNAS":
                pdfBytes = GerarPdf(
                    "Relatorio de estruturas internas",
                    "Identificacao e descricao de Ministerios, Comunidades, Centros, Templos e equivalentes.",
                    await ObterEstruturasInternasAsync(escopo.ComunidadeId, cancellationToken),
                    new[]
                    {
                        new PdfColumn<EstruturaInternaRelatorioDto>("Tipo", item => item.Tipo),
                        new PdfColumn<EstruturaInternaRelatorioDto>("Codigo", item => item.Codigo),
                        new PdfColumn<EstruturaInternaRelatorioDto>("Nome", item => item.Nome),
                        new PdfColumn<EstruturaInternaRelatorioDto>("Comunidade", item => item.Comunidade),
                        new PdfColumn<EstruturaInternaRelatorioDto>("Provincia", item => item.Provincia),
                        new PdfColumn<EstruturaInternaRelatorioDto>("Municipio", item => item.Municipio),
                        new PdfColumn<EstruturaInternaRelatorioDto>("Responsavel", item => item.Responsavel),
                        new PdfColumn<EstruturaInternaRelatorioDto>("Estado", item => item.Estado),
                    });
                fileName = "relatorio-estruturas-internas.pdf";
                break;

            case "LUGARESCULTO":
                pdfBytes = GerarPdf(
                    "Relatorio de lugares de culto",
                    "Numero e localizacao por provincia, municipio e estrutura interna.",
                    await ObterLugaresCultoAsync(escopo.ComunidadeId, cancellationToken),
                    new[]
                    {
                        new PdfColumn<LugarCultoRelatorioDto>("Provincia", item => item.Provincia),
                        new PdfColumn<LugarCultoRelatorioDto>("Municipio", item => item.Municipio),
                        new PdfColumn<LugarCultoRelatorioDto>("Estrutura", item => item.EstruturaInterna),
                        new PdfColumn<LugarCultoRelatorioDto>("N. lugares", item => item.NumeroLugaresCulto.ToString("N0")),
                        new PdfColumn<LugarCultoRelatorioDto>("Localizacoes", item => item.Localizacoes),
                    });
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
                pdfBytes = GerarPdf(
                    "Relatorio de responsaveis",
                    "Indicacao dos responsaveis provinciais, municipais e locais.",
                    await ObterResponsaveisAsync(escopo.ComunidadeId, cancellationToken),
                    new[]
                    {
                        new PdfColumn<ResponsavelRelatorioDto>("Ambito", item => item.Ambito),
                        new PdfColumn<ResponsavelRelatorioDto>("Provincia", item => item.Provincia),
                        new PdfColumn<ResponsavelRelatorioDto>("Municipio", item => item.Municipio),
                        new PdfColumn<ResponsavelRelatorioDto>("Estrutura", item => item.EstruturaInterna),
                        new PdfColumn<ResponsavelRelatorioDto>("Nome", item => item.EstruturaNome),
                        new PdfColumn<ResponsavelRelatorioDto>("Responsavel", item => item.Responsavel),
                    });
                fileName = "relatorio-responsaveis.pdf";
                break;

            case "ESTATISTICOS":
                pdfBytes = GerarPdf(
                    "Relatorio estatistico",
                    "Indicadores consolidados por pessoas, fieis, estruturas, provincias, municipios, genero e faixa etaria.",
                    await ObterEstatisticosAsync(escopo.ComunidadeId, cancellationToken),
                    new[]
                    {
                        new PdfColumn<EstatisticaRelatorioDto>("Grupo", item => item.Grupo),
                        new PdfColumn<EstatisticaRelatorioDto>("Indicador", item => item.Indicador),
                        new PdfColumn<EstatisticaRelatorioDto>("Quantidade", item => item.Quantidade.ToString("N0")),
                        new PdfColumn<EstatisticaRelatorioDto>("Percentual", item => item.Percentual.HasValue ? $"{item.Percentual.Value:N1}%" : "-"),
                    });
                fileName = "relatorio-estatistico.pdf";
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
            .AsNoTracking()
            .Where(item => comunidadeId == null || item.Id == comunidadeId)
            .Select(item => new EstruturaInternaRelatorioDto(
                "COMUNIDADE",
                item.CodigoComunidade,
                item.Nome,
                item.Nome,
                item.Municipio.Provincia.Provincia1 ?? "Não informado",
                item.Municipio.Municipio1 ?? "Não informado",
                item.Bairro,
                item.Rua,
                item.NomeLider,
                item.IsActivo ? "ATIVA" : "INATIVA",
                $"Comunidade localizada em {item.Bairro}{(item.Rua != null ? $", {item.Rua}" : string.Empty)}."))
            .ToListAsync(cancellationToken);

        var estruturas = await _dbContext.EstruturasIgrejas
            .Include(item => item.Comunidade)
            .Include(item => item.TipoEstrutura)
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .AsNoTracking()
            .Where(item => comunidadeId == null || item.ComunidadeId == comunidadeId)
            .Select(item => new EstruturaInternaRelatorioDto(
                item.TipoEstrutura.Nome,
                item.Credencial,
                item.Nome,
                item.Comunidade.Nome,
                item.Municipio.Provincia.Provincia1 ?? "Não informado",
                item.Municipio.Municipio1 ?? "Não informado",
                item.Bairro,
                item.Rua,
                item.NomeLider,
                item.IsActive ? "ATIVA" : "INATIVA",
                $"{item.TipoEstrutura.Nome} vinculado à comunidade {item.Comunidade.Nome}."))
            .ToListAsync(cancellationToken);

        return comunidades.Concat(estruturas).OrderBy(item => item.Provincia).ThenBy(item => item.Municipio).ThenBy(item => item.Tipo).ToList();
    }

    private async Task<List<LugarCultoRelatorioDto>> ObterLugaresCultoAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var lugares = new List<LugarCultoItem>();

        var comunidades = await _dbContext.Comunidades
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .AsNoTracking()
            .Where(item => item.IsActivo && (comunidadeId == null || item.Id == comunidadeId))
            .ToListAsync(cancellationToken);

        lugares.AddRange(comunidades.Select(item => new LugarCultoItem(
            item.Municipio.Provincia.Provincia1 ?? "Não informado",
            item.Municipio.Municipio1 ?? "Não informado",
            "COMUNIDADE",
            item.Nome,
            item.Bairro,
            item.Rua)));

        var estruturas = await _dbContext.EstruturasIgrejas
            .Include(item => item.TipoEstrutura)
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        lugares.AddRange(estruturas.Select(item => new LugarCultoItem(
            item.Municipio.Provincia.Provincia1 ?? "Não informado",
            item.Municipio.Municipio1 ?? "Não informado",
            item.TipoEstrutura.Nome,
            item.Nome,
            item.Bairro,
            item.Rua)));

        var resultado = lugares
            .GroupBy(item => new { item.Provincia, item.Municipio, item.EstruturaInterna })
            .Select(grupo => new LugarCultoRelatorioDto(
                grupo.Key.Provincia,
                grupo.Key.Municipio,
                grupo.Key.EstruturaInterna,
                grupo.Count(),
                string.Join("; ", grupo.Select(item => $"{item.Nome} - {item.Bairro}{(item.Rua != null ? $", {item.Rua}" : string.Empty)}"))))
            .OrderBy(item => item.Provincia)
            .ThenBy(item => item.Municipio)
            .ThenBy(item => item.EstruturaInterna)
            .ToList();

        return resultado;
    }

    private async Task<List<MinistroCultoRelatorioDto>> ObterMinistrosCultoAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var pessoas = await _dbContext.Pessoas
            .Include(item => item.TipoPessoa)
            .Include(item => item.Genero)
            .Include(item => item.Funcao)
            .Include(item => item.FormacaoAcademicaCadastro)
            .Include(item => item.FormacaoReligiosaCadastro)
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
        var comunidades = await _dbContext.Comunidades
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .AsNoTracking()
            .Where(item => item.IsActivo && (comunidadeId == null || item.Id == comunidadeId))
            .ToListAsync(cancellationToken);

        var comunidadesResponsaveis = comunidades.SelectMany(item => CriarResponsaveis(
            item.Municipio.Provincia.Provincia1 ?? "Não informado",
            item.Municipio.Municipio1 ?? "Não informado",
            "COMUNIDADE",
            item.Nome,
            item.ResponsavelProvincial,
            item.ResponsavelMunicipal,
            item.NomeLider));

        var estruturas = await _dbContext.EstruturasIgrejas
            .Include(item => item.TipoEstrutura)
            .Include(item => item.Municipio)
                .ThenInclude(item => item.Provincia)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        var estruturasResponsaveis = estruturas.SelectMany(item => CriarResponsaveis(
            item.Municipio.Provincia.Provincia1 ?? "Não informado",
            item.Municipio.Municipio1 ?? "Não informado",
            item.TipoEstrutura.Nome,
            item.Nome,
            item.ResponsavelProvincial,
            item.ResponsavelMunicipal,
            item.NomeLider));

        return comunidadesResponsaveis.Concat(estruturasResponsaveis).OrderBy(item => item.Provincia).ThenBy(item => item.Municipio).ThenBy(item => item.EstruturaInterna).ToList();
    }

    private async Task<List<EstatisticaRelatorioDto>> ObterEstatisticosAsync(int? comunidadeId, CancellationToken cancellationToken)
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(1));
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
            .Include(item => item.TipoPessoa)
            .Include(item => item.Genero)
            .Include(item => item.Funcao)
            .Include(item => item.Comunidade)
                .ThenInclude(item => item.Municipio)
                    .ThenInclude(item => item.Provincia)
            .Include(item => item.EstruturaIgreja)
                .ThenInclude(item => item!.TipoEstrutura)
            .AsNoTracking()
            .Where(item => item.IsActive && (comunidadeId == null || item.ComunidadeId == comunidadeId))
            .ToListAsync(cancellationToken);

        var resultado = new List<EstatisticaRelatorioDto>();
        var totalPessoas = pessoas.Count;
        var totalMinistros = pessoas.Count(EhMinistroCulto);
        var totalFieisEstimados = comunidades.Where(item => item.IsActivo).Sum(item => item.NumeroEstimadoFieis ?? 0)
            + estruturas.Where(item => item.IsActive).Sum(item => item.NumeroEstimadoFieis ?? 0);

        if (totalFieisEstimados <= 0)
        {
            totalFieisEstimados = totalPessoas;
        }

        resultado.Add(new EstatisticaRelatorioDto("Resumo geral", "Comunidades ativas", comunidades.Count(item => item.IsActivo), null));
        resultado.Add(new EstatisticaRelatorioDto("Resumo geral", "Estruturas ativas", estruturas.Count(item => item.IsActive), null));
        resultado.Add(new EstatisticaRelatorioDto("Resumo geral", "Lugares de culto", comunidades.Count(item => item.IsActivo) + estruturas.Count(item => item.IsActive), null));
        resultado.Add(new EstatisticaRelatorioDto("Resumo geral", "Pessoas cadastradas", totalPessoas, null));
        resultado.Add(new EstatisticaRelatorioDto("Resumo geral", "Ministros/servos de culto", totalMinistros, Percentual(totalMinistros, totalPessoas)));
        resultado.Add(new EstatisticaRelatorioDto("Resumo geral", "Fiéis estimados", totalFieisEstimados, null));

        resultado.AddRange(CriarGrupo("Pessoas por género", pessoas.GroupBy(item => item.Genero.Nome), totalPessoas));
        resultado.AddRange(CriarGrupo("Pessoas por tipo", pessoas.GroupBy(item => item.TipoPessoa.Nome), totalPessoas));
        resultado.AddRange(CriarGrupo("Pessoas por faixa etária", pessoas.GroupBy(item => ObterFaixaEtaria(item.DataNascimento, hoje)), totalPessoas));
        resultado.AddRange(CriarGrupo("Pessoas por província", pessoas.GroupBy(item => item.Comunidade.Municipio.Provincia.Provincia1 ?? "Não informado"), totalPessoas));
        resultado.AddRange(CriarGrupo("Pessoas por município", pessoas.GroupBy(item => item.Comunidade.Municipio.Municipio1 ?? "Não informado"), totalPessoas));

        var lugares = comunidades
            .Where(item => item.IsActivo)
            .Select(item => new
            {
                Tipo = "COMUNIDADE",
                Provincia = item.Municipio.Provincia.Provincia1 ?? "Não informado",
                Municipio = item.Municipio.Municipio1 ?? "Não informado"
            })
            .Concat(estruturas.Where(item => item.IsActive).Select(item => new
            {
                Tipo = item.TipoEstrutura.Nome,
                Provincia = item.Municipio.Provincia.Provincia1 ?? "Não informado",
                Municipio = item.Municipio.Municipio1 ?? "Não informado"
            }))
            .ToList();

        resultado.AddRange(CriarGrupo("Lugares por tipo", lugares.GroupBy(item => item.Tipo), lugares.Count));
        resultado.AddRange(CriarGrupo("Lugares por província", lugares.GroupBy(item => item.Provincia), lugares.Count));
        resultado.AddRange(CriarGrupo("Lugares por município", lugares.GroupBy(item => item.Municipio), lugares.Count));

        return resultado;
    }

    private static IEnumerable<EstatisticaRelatorioDto> CriarGrupo<T>(
        string grupo,
        IEnumerable<IGrouping<string, T>> agrupamentos,
        int total)
    {
        return agrupamentos
            .Select(item => new EstatisticaRelatorioDto(grupo, item.Key, item.Count(), Percentual(item.Count(), total)))
            .OrderByDescending(item => item.Quantidade)
            .ThenBy(item => item.Indicador);
    }

    private static decimal? Percentual(int quantidade, int total)
    {
        return total <= 0 ? null : Math.Round(quantidade * 100m / total, 1);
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

    private static IEnumerable<ResponsavelRelatorioDto> CriarResponsaveis(
        string provincia,
        string municipio,
        string estruturaInterna,
        string estruturaNome,
        string? responsavelProvincial,
        string? responsavelMunicipal,
        string? nomeLider)
    {
        if (!string.IsNullOrWhiteSpace(responsavelProvincial))
        {
            yield return new ResponsavelRelatorioDto("PROVINCIAL", provincia, municipio, estruturaInterna, estruturaNome, responsavelProvincial.Trim());
        }

        if (!string.IsNullOrWhiteSpace(responsavelMunicipal))
        {
            yield return new ResponsavelRelatorioDto("MUNICIPAL", provincia, municipio, estruturaInterna, estruturaNome, responsavelMunicipal.Trim());
        }

        if (!string.IsNullOrWhiteSpace(nomeLider))
        {
            yield return new ResponsavelRelatorioDto("LOCAL", provincia, municipio, estruturaInterna, estruturaNome, nomeLider.Trim());
        }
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
            <= 12 => "0-12",
            <= 17 => "13-17",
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
        string EstruturaInterna,
        string Nome,
        string Bairro,
        string? Rua);

    private sealed record PdfColumn<T>(string Titulo, Func<T, string?> Valor);
}

public sealed record EstruturaInternaRelatorioDto(
    string Tipo,
    string? Codigo,
    string Nome,
    string Comunidade,
    string Provincia,
    string Municipio,
    string Bairro,
    string? Rua,
    string? Responsavel,
    string Estado,
    string Descricao);

public sealed record LugarCultoRelatorioDto(
    string Provincia,
    string Municipio,
    string EstruturaInterna,
    int NumeroLugaresCulto,
    string Localizacoes);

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

public sealed record FieisRelatorioDto(
    string Genero,
    string FaixaEtaria,
    string Provincia,
    string Municipio,
    string EstruturaInterna,
    string EstruturaNome,
    int NumeroEstimadoFieis);

public sealed record ResponsavelRelatorioDto(
    string Ambito,
    string Provincia,
    string Municipio,
    string EstruturaInterna,
    string EstruturaNome,
    string Responsavel);

public sealed record EstatisticaRelatorioDto(
    string Grupo,
    string Indicador,
    int Quantidade,
    decimal? Percentual);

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
