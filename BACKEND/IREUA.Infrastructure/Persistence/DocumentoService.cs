using System.Data;
using System.Globalization;
using IREUA.Application.Abstractions.Services;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace IREUA.Infrastructure.Persistence;

public sealed class DocumentoService : IDocumentoService
{
    private readonly IREUADbContext _context;
    private readonly string _validationBaseUrl;
    private readonly string _credentialValidationBaseUrl;
    private readonly string _igrejaNome;
    private readonly string? _lema;
    private readonly string? _logoUrl;
    private readonly string? _website;
    private readonly string? _telefone;

    public DocumentoService(IREUADbContext context, IConfiguration configuration)
    {
        _context = context;
        _validationBaseUrl = configuration["Documentos:ValidationBaseUrl"]
            ?? "https://sistema.ireua.org/validar-documento";
        _credentialValidationBaseUrl = configuration["Credenciais:ValidationBaseUrl"]
            ?? "https://sistema.ireua.org/validar-credencial";
        _igrejaNome = configuration["Credenciais:IgrejaNome"]
            ?? "IGREJA DE REAVIVAMENTO ESPIRITUAL UNIDA DE ANGOLA";
        _lema = configuration["Credenciais:Lema"];
        _logoUrl = configuration["Credenciais:LogoUrl"];
        _website = configuration["Credenciais:Website"];
        _telefone = configuration["Credenciais:Telefone"];
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<DocumentoGeradoResultadoDto> EmitirDocumentoAsync(
        EmitirDocumentoDto dto,
        CancellationToken cancellationToken = default)
    {
        var anoAtual = DateTime.UtcNow.Year;
        var strategy = _context.Database.CreateExecutionStrategy();

        var documentoId = 0;
        var numeroGerado = string.Empty;
        var codigoValidacao = Guid.Empty;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            try
            {
                var template = await _context.TemplatesDocumentos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == dto.TemplateId, cancellationToken)
                    ?? throw new InvalidOperationException("Template de documento não encontrado.");

                var serie = await _context.SeriesDocumentos
                    .FromSqlInterpolated($"""
                        SELECT * FROM SeriesDocumento WITH (UPDLOCK, HOLDLOCK)
                        WHERE TemplateId = {dto.TemplateId} AND Ano = {anoAtual} AND Ativa = 1
                        """)
                    .FirstOrDefaultAsync(cancellationToken);

                if (serie is null)
                {
                    var sigla = GerarSiglaDocumento(template.Nome);
                    serie = new SeriesDocumento(dto.TemplateId, sigla, anoAtual.ToString(), anoAtual, 0);
                    await _context.SeriesDocumentos.AddAsync(serie, cancellationToken);
                }

                serie.RegistrarDocumentoEmitido();
                await _context.SaveChangesAsync(cancellationToken);

                numeroGerado = $"{serie.SiglaDoc} {serie.Numerador:000}/{anoAtual}";
                var dataEmissao = DateTime.UtcNow;
                var dataFim = dataEmissao.AddMonths(dto.ValidadeMeses);
                codigoValidacao = Guid.NewGuid();

                var documento = new DocumentosEmitido(
                    serie.Id,
                    numeroGerado,
                    dto.PessoaId,
                    dto.ComunidadeId,
                    dto.EstruturaIgrejaId,
                    template.CabecalhoTemplate,
                    template.ClausulaGarantiaTemplate,
                    template.ClausulaEncerramentoTemplate,
                    dto.Bairro,
                    dto.Rua,
                    dto.ValidadeMeses,
                    dataEmissao,
                    dto.AssinantePrincipalId,
                    dto.AssinanteAuxiliarId,
                    dataEmissao,
                    dataFim,
                    codigoValidacao);

                await _context.DocumentosEmitidos.AddAsync(documento, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                documentoId = documento.Id;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });

        var docCompleto = await ObterDocumentoCompletoAsync(documentoId, cancellationToken)
            ?? throw new InvalidOperationException("Documento emitido não encontrado após gravação.");

        var urlValidacao = MontarUrlValidacao(codigoValidacao);

        return new DocumentoGeradoResultadoDto(
            documentoId,
            numeroGerado,
            codigoValidacao,
            urlValidacao,
            $"/api/DocumentosEmitido/{documentoId}/pdf",
            MontarTextoDeclaracao(docCompleto),
            GerarQrCodeBase64(urlValidacao));
    }

    public async Task<ValidacaoDocumentoResultadoDto?> ObterDadosValidacaoPublicaAsync(
        Guid codigoValidacao,
        CancellationToken cancellationToken = default)
    {
        var doc = await _context.DocumentosEmitidos
            .Include(d => d.Serie)
                .ThenInclude(s => s.Template)
            .Include(d => d.Pessoa)
                .ThenInclude(p => p.Funcao)
            .Include(d => d.Comunidade)
                .ThenInclude(c => c.Municipio)
                    .ThenInclude(m => m.Provincia)
            .Include(d => d.EstruturaIgreja)
                .ThenInclude(e => e!.Municipio)
                    .ThenInclude(m => m.Provincia)
            .Include(d => d.AssinantePrincipal)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.CodigoValidacao == codigoValidacao, cancellationToken);

        if (doc is null)
        {
            return null;
        }

        var dataValidade = doc.DataFim != default
            ? doc.DataFim
            : doc.DataEmissao.AddMonths(doc.ValidadeMeses);
        var status = DateTime.UtcNow > dataValidade ? "EXPIRADO" : "VALIDO";
        var municipio = doc.EstruturaIgreja?.Municipio ?? doc.Comunidade.Municipio;
        var provincia = municipio.Provincia;

        return new ValidacaoDocumentoResultadoDto(
            doc.NumeroDocumento,
            doc.Serie.Template.Nome,
            status,
            doc.DataEmissao,
            dataValidade,
            doc.Pessoa.Nome.ToUpperInvariant(),
            doc.Pessoa.NumeroDocumento ?? "---",
            doc.Pessoa.Funcao?.Nome ?? "---",
            doc.Comunidade.Nome,
            doc.Comunidade.CodigoComunidade ?? $"COM-{doc.ComunidadeId:00}",
            doc.EstruturaIgreja?.Nome ?? "Não Aplicável",
            provincia.Provincia1 ?? "---",
            municipio.Municipio1 ?? "---",
            doc.Bairro,
            doc.Rua ?? "---",
            doc.AssinantePrincipal.Nome,
            MontarCargoAssinante(doc.AssinantePrincipal));
    }

    public async Task<DocumentoPdfResultadoDto?> GerarPdfDocumentoEmitidoAsync(
        int documentoId,
        CancellationToken cancellationToken = default)
    {
        var doc = await ObterDocumentoCompletoAsync(documentoId, cancellationToken);
        if (doc is null)
        {
            return null;
        }

        var anoExercicio = await ObterAnoExercicioAsync(doc.DataEmissao.Year, cancellationToken);
        var credencial = EhTemplateCredencial(doc) ? MontarCredencial(doc, anoExercicio) : null;
        var urlValidacao = credencial?.UrlValidacao ?? MontarUrlValidacao(doc.CodigoValidacao);
        var qrCodeBytes = GerarQrCodeBytes(urlValidacao);
        var pdfBytes = GerarPdfPorTemplate(doc, credencial, urlValidacao, qrCodeBytes);
        var prefixo = ObterPrefixoArquivo(doc, credencial);
        var fileName = $"{prefixo}-{doc.NumeroDocumento.Replace("/", "-").Replace(" ", "-").ToLowerInvariant()}.pdf";

        return new DocumentoPdfResultadoDto(fileName, pdfBytes);
    }

    public async Task<DocumentoPdfResultadoDto?> GerarPdfDocumentoEmitidoPorCodigoAsync(
        Guid codigoValidacao,
        CancellationToken cancellationToken = default)
    {
        var doc = await ObterDocumentoCompletoPorCodigoAsync(codigoValidacao, cancellationToken);
        if (doc is null)
        {
            return null;
        }

        var anoExercicio = await ObterAnoExercicioAsync(doc.DataEmissao.Year, cancellationToken);
        var credencial = EhTemplateCredencial(doc) ? MontarCredencial(doc, anoExercicio) : null;
        var urlValidacao = credencial?.UrlValidacao ?? MontarUrlValidacao(doc.CodigoValidacao);
        var qrCodeBytes = GerarQrCodeBytes(urlValidacao);
        var pdfBytes = GerarPdfPorTemplate(doc, credencial, urlValidacao, qrCodeBytes);
        var prefixo = ObterPrefixoArquivo(doc, credencial);
        var fileName = $"{prefixo}-{doc.NumeroDocumento.Replace("/", "-").Replace(" ", "-").ToLowerInvariant()}.pdf";

        return new DocumentoPdfResultadoDto(fileName, pdfBytes);
    }

    public async Task<CredencialResultadoDto?> ObterCredencialAsync(
        int documentoId,
        CancellationToken cancellationToken = default)
    {
        var doc = await ObterDocumentoCompletoAsync(documentoId, cancellationToken);
        if (doc is null || !EhTemplateCredencial(doc)) return null;
        var anoExercicio = await ObterAnoExercicioAsync(doc.DataEmissao.Year, cancellationToken);
        return MontarCredencial(doc, anoExercicio);
    }

    public async Task<CredencialResultadoDto?> ObterCredencialPorCodigoAsync(
        Guid codigoValidacao,
        CancellationToken cancellationToken = default)
    {
        var doc = await ObterDocumentoCompletoPorCodigoAsync(codigoValidacao, cancellationToken);
        if (doc is null || !EhTemplateCredencial(doc)) return null;
        var anoExercicio = await ObterAnoExercicioAsync(doc.DataEmissao.Year, cancellationToken);
        return MontarCredencial(doc, anoExercicio);
    }

    private Task<DocumentosEmitido?> ObterDocumentoCompletoAsync(int documentoId, CancellationToken cancellationToken)
    {
        return ObterDocumentoCompletoQuery()
            .FirstOrDefaultAsync(d => d.Id == documentoId, cancellationToken);
    }

    private Task<DocumentosEmitido?> ObterDocumentoCompletoPorCodigoAsync(Guid codigoValidacao, CancellationToken cancellationToken)
    {
        return ObterDocumentoCompletoQuery()
            .FirstOrDefaultAsync(d => d.CodigoValidacao == codigoValidacao, cancellationToken);
    }

    private IQueryable<DocumentosEmitido> ObterDocumentoCompletoQuery()
    {
        return _context.DocumentosEmitidos
            .Include(d => d.Serie)
                .ThenInclude(s => s.Template)
            .Include(d => d.Pessoa)
                .ThenInclude(p => p.Funcao)
            .Include(d => d.Pessoa)
                .ThenInclude(p => p.Municipio!)
                    .ThenInclude(m => m.Provincia)
            .Include(d => d.Comunidade)
                .ThenInclude(c => c.Municipio)
                    .ThenInclude(m => m.Provincia)
            .Include(d => d.Comunidade)
                .ThenInclude(c => c.Contactos)
                    .ThenInclude(c => c.TipoContacto)
            .Include(d => d.EstruturaIgreja)
                .ThenInclude(e => e!.Municipio)
                    .ThenInclude(m => m.Provincia)
            .Include(d => d.EstruturaIgreja)
                .ThenInclude(e => e!.TipoEstrutura)
            .Include(d => d.EstruturaIgreja)
                .ThenInclude(e => e!.Contactos)
                    .ThenInclude(c => c.TipoContacto)
            .Include(d => d.AssinantePrincipal)
            .Include(d => d.AssinanteAuxiliar)
            .AsNoTracking();
    }

    private string GerarQrCodeBase64(string urlValidacao)
    {
        return Convert.ToBase64String(GerarQrCodeBytes(urlValidacao));
    }

    private static byte[] GerarQrCodeBytes(string urlValidacao)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(urlValidacao, QRCodeGenerator.ECCLevel.M);
        using var qrCode = new PngByteQRCode(qrCodeData);
        return qrCode.GetGraphic(20);
    }

    private string MontarUrlValidacao(Guid codigoValidacao)
    {
        return $"{_validationBaseUrl.TrimEnd('/')}/{codigoValidacao}";
    }

    private CredencialResultadoDto MontarCredencial(DocumentosEmitido doc, int anoExercicio)
    {
        var estrutura = doc.EstruturaIgrejaId.HasValue ? doc.EstruturaIgreja : null;
        var tipo = estrutura is null
            ? "COMUNIDADE"
            : estrutura.TipoEstrutura.Nome.Trim().ToUpperInvariant();
        var codigo = estrutura?.Credencial;
        if (string.IsNullOrWhiteSpace(codigo))
        {
            codigo = estrutura is null
                ? doc.Comunidade.CodigoComunidade ?? $"COM-{doc.ComunidadeId:000}"
                : $"EST-{estrutura.Id:000}";
        }

        var codigoBase = codigo.Trim().ToUpperInvariant();
        var codigoCredencial = codigoBase.StartsWith("CRED-", StringComparison.OrdinalIgnoreCase)
            ? codigoBase
            : $"CRED-{codigoBase}-{anoExercicio}";
        if (!codigoCredencial.EndsWith(anoExercicio.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal))
        {
            codigoCredencial = $"{codigoCredencial}-{anoExercicio}";
        }

        var municipio = estrutura?.Municipio ?? doc.Comunidade.Municipio;
        var contactos = estrutura?.Contactos ?? doc.Comunidade.Contactos;
        var telefone = contactos
            .FirstOrDefault(item =>
                item.TipoContacto.Nome.Contains("TELE", StringComparison.OrdinalIgnoreCase)
                || item.TipoContacto.Nome.Contains("WHATS", StringComparison.OrdinalIgnoreCase))
            ?.Valor ?? _telefone;
        var bairro = estrutura?.Bairro ?? doc.Comunidade.Bairro;
        var rua = estrutura?.Rua ?? doc.Comunidade.Rua;
        var endereco = string.Join(", ", new[]
        {
            string.IsNullOrWhiteSpace(rua) ? null : $"Rua {rua}",
            string.IsNullOrWhiteSpace(bairro) ? null : $"Bairro {bairro}",
            municipio.Municipio1,
            municipio.Provincia?.Provincia1,
        }.Where(item => !string.IsNullOrWhiteSpace(item)));
        var ativo = estrutura?.IsActive ?? doc.Comunidade.IsActivo;
        var nome = estrutura?.Nome ?? doc.Comunidade.Nome;
        var lider = estrutura?.NomeLider ?? doc.Comunidade.NomeLider;
        var codigoVerificacao = FormatarCodigoVerificacao(doc.CodigoValidacao);
        var urlValidacao = $"{_credentialValidationBaseUrl.TrimEnd('/')}/{doc.CodigoValidacao}";

        return new CredencialResultadoDto(
            doc.Id,
            _igrejaNome,
            _lema,
            _logoUrl,
            tipo,
            codigoBase,
            codigoCredencial,
            nome,
            lider,
            endereco,
            municipio.Provincia?.Provincia1,
            municipio.Municipio1,
            ativo ? "ATIVA" : "INATIVA",
            DateOnly.FromDateTime(doc.DataEmissao),
            DateOnly.FromDateTime(doc.DataEmissao.AddMonths(doc.ValidadeMeses)),
            codigoVerificacao,
            urlValidacao,
            _website,
            telefone,
            $"Esta credencial identifica oficialmente esta {(estrutura is null ? "comunidade" : "estrutura da igreja")} no sistema da I.R.E.U.A.");
    }

    private static bool EhTemplateCredencial(DocumentosEmitido doc)
    {
        return doc.Serie.Template.Nome.Contains("CREDENCIAL", StringComparison.OrdinalIgnoreCase);
    }

    private static bool EhTemplatePassePastoral(DocumentosEmitido doc)
    {
        var nome = doc.Serie.Template.Nome;
        return nome.Contains("PASSE", StringComparison.OrdinalIgnoreCase)
            || nome.Contains("IDENTIFICAÇÃO PASTORAL", StringComparison.OrdinalIgnoreCase)
            || nome.Contains("IDENTIFICACAO PASTORAL", StringComparison.OrdinalIgnoreCase);
    }

    private static bool EhTemplateCertificado(DocumentosEmitido doc)
    {
        return doc.Serie.Template.Nome.Contains("CERTIFICADO", StringComparison.OrdinalIgnoreCase);
    }

    private static bool EhTemplateAdesao(DocumentosEmitido doc)
    {
        var nome = doc.Serie.Template.Nome;
        return nome.Contains("ADESÃO", StringComparison.OrdinalIgnoreCase)
            || nome.Contains("ADESAO", StringComparison.OrdinalIgnoreCase);
    }

    private static byte[] GerarPdfPorTemplate(
        DocumentosEmitido doc,
        CredencialResultadoDto? credencial,
        string urlValidacao,
        byte[] qrCodeBytes)
    {
        if (credencial is not null)
        {
            return GerarPdfCredencial(credencial, doc.AssinantePrincipal.Nome, doc.AssinantePrincipal.Cargo, qrCodeBytes);
        }

        if (EhTemplateAdesao(doc))
        {
            return GerarPdfFichaAdesao(doc, urlValidacao, qrCodeBytes);
        }

        if (EhTemplatePassePastoral(doc))
        {
            return GerarPdfPassePastoral(doc, urlValidacao, qrCodeBytes);
        }

        if (EhTemplateCertificado(doc))
        {
            return GerarPdfCertificado(doc, urlValidacao, qrCodeBytes);
        }

        return GerarPdf(doc, urlValidacao, qrCodeBytes);
    }

    private static string ObterPrefixoArquivo(DocumentosEmitido doc, CredencialResultadoDto? credencial)
    {
        if (credencial is not null)
        {
            return "credencial";
        }

        if (EhTemplatePassePastoral(doc))
        {
            return "passe-pastoral";
        }

        if (EhTemplateAdesao(doc))
        {
            return "ficha-adesao";
        }

        return EhTemplateCertificado(doc) ? "certificado" : "documento";
    }

    private async Task<int> ObterAnoExercicioAsync(int anoPadrao, CancellationToken cancellationToken)
    {
        var ano = await _context.ConfiguracaoSistemas
            .AsNoTracking()
            .OrderByDescending(item => item.Id)
            .Select(item => item.AnoExercicio)
            .FirstOrDefaultAsync(cancellationToken);
        return ano > 0 ? ano : anoPadrao;
    }

    private static string FormatarCodigoVerificacao(Guid codigoValidacao)
    {
        var codigo = codigoValidacao.ToString("N").ToUpperInvariant()[..16];
        return string.Join("-", Enumerable.Range(0, 4).Select(indice => codigo.Substring(indice * 4, 4)));
    }

    private static string MontarTextoDeclaracao(DocumentosEmitido doc)
    {
        var nomeEstrutura = doc.EstruturaIgreja?.Nome ?? "_________________";
        var provincia = doc.EstruturaIgreja?.Municipio?.Provincia?.Provincia1 ?? "_________________";
        var municipio = doc.EstruturaIgreja?.Municipio?.Municipio1 ?? "_________________";
        var funcao = doc.Pessoa.Funcao?.Nome ?? "Pastor";
        var codigoComunidade = doc.Comunidade.CodigoComunidade ?? $"COM-{doc.ComunidadeId:00}";

        return $"""
            {doc.CabecalhoAplicado}

            Declaração/ {doc.NumeroDocumento}

            O {funcao} {doc.Pessoa.Nome.ToUpperInvariant()}, portador do Bilhete de Identidade n.º {doc.Pessoa.NumeroDocumento ?? "---"}, encontra-se regularmente vinculado à I.R.E.U.A, exercendo funções pastorais devidamente reconhecidas por esta Instituição Religiosa.

            O referido {funcao} é responsável e coordenador do centro pastoral "{nomeEstrutura}", localizado na Província de {provincia}, Município de {municipio}, Bairro {doc.Bairro}, Rua {doc.Rua ?? "---"}. Parte da estrutura eclesiástica da Comunidade {doc.Comunidade.Nome} Nº {codigoComunidade}.

            {doc.ClausulaGarantiaAplicada}

            {doc.ClausulaEncerramentoAplicada}

            Gabinete do Secretário Geral da I.R.E.U.A, em Luanda, aos {doc.DataEmissao:dd} de {doc.DataEmissao:MMMM} de {doc.DataEmissao:yyyy}.

                                              {doc.AssinantePrincipal.Cargo}
                                            __________________________
                                              {doc.AssinantePrincipal.TituloEclesiastico ?? string.Empty}
                                              {doc.AssinantePrincipal.Nome}
            """;
    }

    private static byte[] GerarPdf(DocumentosEmitido doc, string urlValidacao, byte[] qrCodeBytes)
    {
        var cultura = CultureInfo.GetCultureInfo("pt-PT");
        var logoBytes = CarregarLogo();
        var funcao = doc.Pessoa.Funcao?.Nome ?? "Pastor";
        var nomeEstrutura = doc.EstruturaIgreja?.Nome ?? "_________________";
        var municipio = doc.EstruturaIgreja?.Municipio ?? doc.Comunidade.Municipio;
        var provincia = municipio.Provincia;
        var codigoComunidade = doc.Comunidade.CodigoComunidade ?? $"COM-{doc.ComunidadeId:00}";

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(28);
                page.DefaultTextStyle(text => text.FontFamily("Times New Roman").FontSize(10.5f).LineHeight(1.2f));

                page.Background()
                    .Border(1)
                    .BorderColor(Colors.Grey.Lighten1)
                    .Padding(4)
                    .Border(2)
                    .BorderColor(Colors.Black);

                page.Content()
                    .PaddingHorizontal(20)
                    .PaddingTop(20)
                    .PaddingBottom(8)
                    .ScaleToFit()
                    .Column(column =>
                    {
                        column.Spacing(8);

                        column.Item().Row(header =>
                        {
                            header.ConstantItem(78)
                                .Height(84)
                                .AlignCenter()
                                .AlignMiddle()
                                .Image(logoBytes)
                                .FitArea();

                            header.RelativeItem()
                                .PaddingLeft(14)
                                .AlignMiddle()
                                .Column(title =>
                                {
                                    title.Spacing(3);

                                    title.Item().AlignCenter().Text("I.R.E.U.A")
                                        .Bold()
                                        .FontSize(34)
                                        .FontColor("#8FA6C1");

                                    title.Item().AlignCenter()
                                        .Text("Igreja de Reavivamento Espiritual Unida de Angola")
                                        .Bold()
                                        .FontSize(13);

                                    title.Item().AlignCenter()
                                        .Text("Decreto Executivo nº85/24, publicado no Diário da República Série I, Nº79 de 29 de Abril de 2024, no quadro da Lei nº12/19, de 14 de Maio - Lei sobre a Liberdade de Religião e Culto.")
                                        .Italic()
                                        .FontSize(7.2f)
                                        .FontColor(Colors.Grey.Darken2);
                                });
                        });

                        column.Item().PaddingTop(3).Column(divider =>
                        {
                            divider.Item().LineHorizontal(2).LineColor(Colors.Black);
                            divider.Item().PaddingTop(2).LineHorizontal(0.7f).LineColor(Colors.Grey.Medium);
                        });

                        column.Item().PaddingTop(5).AlignCenter().Text("GABINETE DO SECRETÁRIO GERAL")
                            .Bold()
                            .Underline()
                            .FontSize(14);

                        column.Item().PaddingLeft(34).Text(text =>
                        {
                            text.DefaultTextStyle(style => style
                                .Bold()
                                .FontSize(11)
                                .FontColor(Colors.Black));
                            text.Line("Visto");
                            text.Line("Do Pastor Presidente");
                        });

                        column.Item().PaddingTop(18).AlignCenter().Text($"Declaração/ {doc.NumeroDocumento}")
                            .Bold()
                            .FontSize(19);

                        column.Item().PaddingTop(7).Text(doc.CabecalhoAplicado).Justify();

                        column.Item().Text(text =>
                        {
                            text.Justify();
                            text.Span("O ");
                            text.Span(funcao).Bold();
                            text.Span($" {doc.Pessoa.Nome.ToUpperInvariant()}, portador do ");
                            text.Span($"Bilhete de Identidade n.º {doc.Pessoa.NumeroDocumento ?? "---"}").Bold();
                            text.Span(", encontra-se ");
                            text.Span("regularmente vinculado à I.R.E.U.A").Bold();
                            text.Span(", exercendo funções pastorais devidamente reconhecidas por esta Instituição Religiosa.");
                        });

                        column.Item().Text(text =>
                        {
                            text.Justify();
                            text.Span($"O referido {funcao} é ");
                            text.Span("responsável e coordenador").Bold();
                            text.Span($" do centro pastoral \"{nomeEstrutura}\", localizado na ");
                            text.Span($"Província de {provincia.Provincia1 ?? "---"}").Bold();
                            text.Span(", ");
                            text.Span($"Município de {municipio.Municipio1 ?? "---"}").Bold();
                            text.Span(", ");
                            text.Span($"Bairro {doc.Bairro}").Bold();
                            text.Span(" ");
                            text.Span($"Rua {doc.Rua ?? "---"}").Bold();
                            text.Span($". Parte da estrutura eclesiástica da Comunidade {doc.Comunidade.Nome} Nº {codigoComunidade}.");
                        });

                        column.Item().Text(doc.ClausulaGarantiaAplicada).Justify();
                        column.Item().Text(doc.ClausulaEncerramentoAplicada).Justify();

                        column.Item().Text(
                                $"Por ser verdade emitiu-se a presente declaração, que tem validade de {doc.ValidadeMeses} meses, devidamente assinada e autenticada com o selo branco em uso nesta igreja.")
                            .Justify();

                        column.Item().PaddingTop(8).Text(
                                $"Gabinete do Secretário Geral da I.R.E.U.A, em Luanda, aos {doc.DataEmissao.ToString("dd", cultura)} de {doc.DataEmissao.ToString("MMMM", cultura)} de {doc.DataEmissao:yyyy}.")
                            .Justify();

                        column.Item().PaddingTop(20).Row(row =>
                        {
                            row.RelativeItem().AlignCenter().Column(signature =>
                            {
                                signature.Item().AlignCenter().Text(doc.AssinantePrincipal.Cargo).Bold().FontSize(10);
                                signature.Item().PaddingTop(16).AlignCenter().Text("__________________________");
                                signature.Item().AlignCenter().Text(doc.AssinantePrincipal.TituloEclesiastico ?? "PRESBÍTERO").Bold().FontSize(10);
                                signature.Item().AlignCenter().Text(doc.AssinantePrincipal.Nome).Bold().FontSize(10);
                            });

                            row.RelativeItem().AlignCenter().Column(signature =>
                            {
                                var auxiliar = doc.AssinanteAuxiliar;
                                signature.Item().AlignCenter().Text(auxiliar?.Cargo ?? string.Empty).Bold().FontSize(10);
                                signature.Item().PaddingTop(16).AlignCenter().Text("__________________________");
                                signature.Item().AlignCenter().Text(auxiliar?.TituloEclesiastico ?? "PRESBÍTERO").Bold().FontSize(10);
                                signature.Item().AlignCenter().Text(auxiliar?.Nome ?? string.Empty).Bold().FontSize(10);
                            });
                        });

                    });

                page.Footer()
                    .PaddingHorizontal(20)
                    .PaddingBottom(12)
                    .Column(footer =>
                    {
                        footer.Item().Row(row =>
                        {
                            row.ConstantItem(62).Image(qrCodeBytes);

                            row.RelativeItem().AlignMiddle().Column(info =>
                            {
                                info.Item().PaddingLeft(10).Text("Validação digital").Bold().FontSize(9);
                                info.Item().PaddingLeft(10).Text(urlValidacao).FontSize(7).FontColor(Colors.Grey.Darken2);
                                info.Item().PaddingLeft(10).Text($"Código: {doc.CodigoValidacao}").FontSize(7).FontColor(Colors.Grey.Darken2);
                            });
                        });

                        footer.Item().PaddingTop(6).Text(text =>
                        {
                            text.AlignCenter();
                            text.DefaultTextStyle(style => style
                                .Bold()
                                .Italic()
                                .FontSize(8.5f)
                                .FontColor("#112A4D"));
                            text.Line("I.R.E.U.A Membro da fundação C.I.R.A: Conselho das Igrejas de Reavivamento de Angola");
                            text.Line("DIÁRIO DA REPÚBLICA: SERIE III Nº 23 DE 23 DE FEVEREIRO DE 2005");
                            text.Line("TEL: 923 616100 – G.P.P / NIF: 5000729965");
                        });
                    });
            });
        }).GeneratePdf();
    }

    private static byte[] GerarPdfFichaAdesao(DocumentosEmitido doc, string urlValidacao, byte[] qrCodeBytes)
    {
        var logoBytes = CarregarLogo();
        var cultura = CultureInfo.GetCultureInfo("pt-PT");
        var estrutura = doc.EstruturaIgreja;

        var tipoEstrutura = estrutura?.TipoEstrutura?.Nome.Trim() ?? "COMUNIDADE";
        var isFeminino = tipoEstrutura.Contains("CONGREGAÇÃO",StringComparison.OrdinalIgnoreCase);

        var adj = isFeminino ? "da" : "do";
        var adjAo = isFeminino ? "à" : "ao";
        var adjA = isFeminino ? "a" : "o";
        /* if (estrutura?.TipoEstrutura?.Nome?.Contains("CONGREGAÇÃO", StringComparison.OrdinalIgnoreCase) == true)
        {
            adj = "da";
            adj_ao = "à";
            adj_A = "a";
        }
        else  {
            adj = "do";
            adj_ao = "ao";
            adj_A = "o";
        } */



        var entidadeNome = estrutura?.Nome ?? doc.Comunidade.Nome;
        var entidadeLider = estrutura?.NomeLider ?? doc.Comunidade.NomeLider ?? doc.Pessoa.Nome;
        var municipio = estrutura?.Municipio ?? doc.Comunidade.Municipio;
        var provincia = municipio.Provincia;
        var contactos = estrutura?.Contactos ?? doc.Comunidade.Contactos;
        var telefone = string.IsNullOrWhiteSpace(doc.Pessoa.Telefone)
            ? ObterContacto(contactos, "TELE", "WHATS") ?? "---"
            : doc.Pessoa.Telefone.Trim();
        var email = string.IsNullOrWhiteSpace(doc.Pessoa.Email)
            ? ObterContacto(contactos, "EMAIL", "E-MAIL", "MAIL") ?? "---"
            : doc.Pessoa.Email.Trim();
        var bairroPessoa = doc.Pessoa.Bairro;
        var ruaPessoa = doc.Pessoa.Rua;
        var municipioPessoa = doc.Pessoa.Municipio;
        var provinciaPessoa = municipioPessoa?.Provincia;
        var membros = estrutura?.NumeroEstimadoFieis ?? doc.Comunidade.NumeroEstimadoFieis;
        var representanteCargo = doc.Pessoa.Funcao?.Nome ?? "Representante legal";
        var fotoBytes = CarregarFotoPessoa(doc.Pessoa.FotoUrl);
        var enderecoPessoa = string.Join(", ", new[]
        {
            string.IsNullOrWhiteSpace(ruaPessoa) ? null : $"Rua {ruaPessoa}",
            string.IsNullOrWhiteSpace(bairroPessoa) ? null : $"Bairro {bairroPessoa}"
          /*   municipioPessoa?.Municipio1,
            provinciaPessoa?.Provincia1 */
        }.Where(item => !string.IsNullOrWhiteSpace(item)));

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                ConfigurarPaginaFicha(page);
                CabecalhoFicha(page, logoBytes);
                page.Content().Element(content =>
                {
                    content.DefaultTextStyle(text => text.FontSize(10.5f).LineHeight(1.18f)).Column(column =>
                    {
                        column.Spacing(6);
                        TituloFicha(column, "FICHA DE ADESÃO DE MINISTÉRIOS, CENTROS, E CONGREGAÇÕES");

                        column.Item().Row(row =>
                        {
                            row.RelativeItem();
                            row.ConstantItem(95)
                                .Height(127)
                                .AlignTop()
                                .Border(1)
                                .BorderColor(Colors.Grey.Medium)
                                .Background(Colors.Grey.Lighten3)
                                .Element(photo =>
                                {
                                    if (fotoBytes is { Length: > 0 })
                                    {
                                        photo.Image(fotoBytes).FitArea();
                                    }
                                    else
                                    {
                                        photo.AlignCenter().AlignMiddle().Text("FOTO").Bold().FontSize(12).FontColor(Colors.Grey.Darken1);
                                    }
                                });
                        });

                        column.Item().PaddingTop(4).PaddingBottom(10).AlignCenter().Text("IDENTIFICAÇÃO").Bold().FontSize(14);

                        CampoLinha(column, "Nome ", entidadeNome);
                        CampoLinha(column, "Nome Responsável", entidadeLider);

                        column.Item().Row(row =>
                        {
                            CampoCurto(row, "Data de Nascimento", doc.Pessoa.DataNascimento?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "---");
                            CampoCurto(row, "Nacionalidade", "ANGOLANA");
                        });

                        CampoLinha(column, "Bilhete de Identidade/Passaporte", doc.Pessoa.NumeroDocumento ?? "---");

                        column.Item().Row(row =>
                        {
                            CampoCurto(row, "Telefone", telefone);
                            CampoCurto(row, "E-mail", email);
                        });

                        CampoLinha(column, "Endereço Completo", string.IsNullOrWhiteSpace(enderecoPessoa) ? "---" : enderecoPessoa);

                        column.Item().Row(row =>
                        {
                            CampoCurto(row, "Província", provinciaPessoa?.Provincia1 ?? "---");
                            CampoCurto(row, "Município", municipioPessoa?.Municipio1 ?? "---");
                        });

                        CampoLinha(column, "Número aproximado de membros", membros?.ToString(CultureInfo.InvariantCulture) ?? "---");

                        column.Item().PaddingTop(30).PaddingBottom(10).AlignCenter().Text("DECLARAÇÃO DE ADESÃO").Bold().FontSize(14);
                        column.Item().Text(text =>
                        {
                            text.Justify();
                            text.DefaultTextStyle(style => style.FontSize(10).LineHeight(1.15f));
                            text.Span($"Eu, abaixo assinado, na qualidade de representante legal {adj} ");
                            text.Span(tipoEstrutura).Bold();
                            text.Span(" acima identificado, solicito a adesão à ");

                            text.Span(doc.Comunidade.Nome).Bold();
                            text.Span(", declarando que conheço e aceito os seus princípios, visão, missão, regulamentos internos e estrutura de liderança.");
                        });
                        column.Item().Text(text =>
                        {
                            text.Justify();
                            text.DefaultTextStyle(style => style.FontSize(10).LineHeight(1.15f));
                            text.Span("Declaro ainda que esta adesão é feita de livre e espontânea vontade, comprometendo-me a trabalhar em unidade, respeito e cooperação com a liderança da Comunidade e da I.R.E.U.A.");
                        });
                    });
                });
                RodapeValidacao(page, qrCodeBytes, urlValidacao, doc.CodigoValidacao);
            });

            container.Page(page =>
            {
                ConfigurarPaginaFicha(page);
                page.Content().Column(column =>
                {
                    column.Spacing(9);
                    TituloSecao(column, "TERMO DE COMPROMISSO");
                    column.Item().Text("Ao aderir à Comunidade, comprometemo-nos a:").Bold();

                    var compromissos = new[]
                    {
                        "Respeitar e cumprir os Estatutos, Regulamentos Internos, normas administrativas e orientações emanadas pela liderança da I.R.E.U.A.",
                        "Preservar a unidade, comunhão, ética ministerial e os princípios bíblicos de acordo com a doutrina da I.R.E.U.A.",
                        "Cooperar com os programas, projetos, formações e demais atividades promovidas pela Comunidade e a I.R.E.U.A.",
                        "Respeitar a autoridade espiritual e administrativa da liderança da Comunidade e a I.R.E.U.A, mantendo um relacionamento baseado na honra, submissão bíblica e cooperação.",
                        "Zelar pelo bom testemunho da I.R.E.U.A e da Comunidade perante os seus membros e a sociedade.",
                        $"Informar à liderança da Comunidade qualquer alteração relevante na direção, localização ou funcionamento {adj} {tipoEstrutura}.",
                        "Cumprir as leis da República de Angola aplicáveis às instituições religiosas, bem como todas as disposições legais que regulam o exercício da liberdade religiosa."
                    };

                    for (var i = 0; i < compromissos.Length; i++)
                    {
                        column.Item().Text($"{i + 1}. {compromissos[i]}").Justify();
                    }

                    TituloSecao(column, "OBSERVAÇÃO DA DIREÇÃO DA I.R.E.U.A");
                    column.Item().Text($"A presente adesão não transfere a propriedade {adj} {tipoEstrutura} para as Comunidades.").Justify();
                    column.Item().Text($"O património, bens móveis, bens imóveis, contas bancárias, direitos e demais ativos pertencem exclusivamente {adjAo} {tipoEstrutura} aderente, salvo quando existir instrumento jurídico específico em sentido contrário.").Justify();
                    column.Item().Text($"Todavia, enquanto permanecer, {adjA} {tipoEstrutura} compromete-se a cumprir os Estatutos, Regulamentos Internos, normas disciplinares e decisões legítimas da liderança da I.R.E.U.A, preservando a unidade institucional, doutrinária e administrativa.").Justify();

                    TituloSecao(column, "DECLARAÇÃO FINAL");
                    column.Item().Text("Declaro que todas as informações prestadas são verdadeiras e assumo integral responsabilidade pelo seu conteúdo.").Justify();
                    column.Item().Text("Estou ciente de que o incumprimento dos Estatutos, Regulamentos Internos, princípios doutrinários ou decisões legítimas da liderança poderá resultar em medidas disciplinares, incluindo a suspensão ou cancelamento da presente adesão, nos termos dos regulamentos da I.R.E.U.A.").Justify();

                    column.Item().PaddingTop(5).Row(row =>
                    {
                        /* CampoCurto(row, "Local", municipio.Municipio1 ?? "---"); */
                        CampoCurto(row, "Local", "LUANDA" ?? "---");
                        CampoCurto(row, "Data", doc.DataEmissao.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
                    });
                });
                RodapeValidacao(page, qrCodeBytes, urlValidacao, doc.CodigoValidacao);
            });

            container.Page(page =>
            {
                ConfigurarPaginaFicha(page);
                page.Content().Column(column =>
                {
                    column.Spacing(16);
                    TituloSecao(column, "REPRESENTANTE DO CENTRO/MINISTÉRIO/CONGREGAÇÃO");
                    CampoLinha(column, "Nome", doc.Pessoa.Nome);
                    CampoLinha(column, "Cargo/Função", representanteCargo);
                    LinhaAssinatura(column, "Assinatura");

                    TituloSecao(column, "PELA COMUNIDADE");
                    CampoLinha(column, "Nome", doc.AssinantePrincipal.Nome);
                    CampoLinha(column, "Cargo", doc.AssinantePrincipal.Cargo);
                    LinhaAssinatura(column, "Assinatura");

                    column.Item().Row(row =>
                    {
                        CampoCurto(row, "Data de Aprovação da Adesão", doc.DataEmissao.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
                        CampoCurto(row, "Número de Registo", doc.NumeroDocumento);
                    });

                    column.Item().PaddingTop(56).AlignRight().Width(230).Column(signature =>
                    {
                        signature.Item().AlignCenter().Text("O PASTOR PRESIDENTE").Bold();
                        signature.Item().PaddingTop(18).AlignCenter().Text("___________________________");
                        signature.Item().AlignCenter().Text("REV. NZUZI ANTÓNIO").Bold();
                    });
                });
                RodapeValidacao(page, qrCodeBytes, urlValidacao, doc.CodigoValidacao);
            });
        }).GeneratePdf();

        static void ConfigurarPaginaFicha(PageDescriptor page)
        {
            page.Size(PageSizes.A4);
            page.Margin(48);
            page.DefaultTextStyle(text => text.FontFamily("Times New Roman").FontSize(11).LineHeight(1.25f));
        }

        static void CabecalhoFicha(PageDescriptor page, byte[] logoBytes)
        {
            page.Header().Column(header =>
            {
                header.Item().Row(row =>
                {
                    row.ConstantItem(54).Image(logoBytes).FitArea();
                    row.RelativeItem().AlignCenter().Column(title =>
                    {
                        title.Item().AlignCenter().Text("I.R.E.U.A").Bold().FontSize(18);
                        title.Item().AlignCenter().Text("IGREJA DE REAVIVAMENTO ESPIRITUAL").Bold().FontSize(11);
                        title.Item().AlignCenter().Text("UNIDA DE ANGOLA").Bold().FontSize(11);
                        title.Item().AlignCenter().Text("Sede: Cazenga-Hoji-Ya-Henda Q04 Sector 48 Rua da 10ª, Esquadra da Policial").FontSize(7.5f);
                        title.Item().AlignCenter().Text("DECRETO EXECUTIVO Nº 85/24 - DIÁRIO DA REPÚBLICA: I SÉRIE Nº 79 DE 29 DE ABRIL DE 2024").FontSize(7.5f);
                    });
                    row.ConstantItem(54);
                });
                header.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Darken2);
            });
        }

        static void RodapeValidacao(PageDescriptor page, byte[] qrCodeBytes, string urlValidacao, Guid codigo)
        {
            page.Footer().Row(row =>
            {
                row.ConstantItem(42).Image(qrCodeBytes).FitArea();
                row.RelativeItem().PaddingLeft(8).AlignMiddle().Column(info =>
                {
                    info.Item().Text($"Código: {FormatarCodigoVerificacao(codigo)}").Bold().FontSize(7.5f);
                    info.Item().Text(urlValidacao).FontSize(6.5f).FontColor(Colors.Grey.Darken2);
                });
                row.ConstantItem(70).AlignRight().AlignMiddle().Text(text =>
                {
                    text.DefaultTextStyle(style => style.FontSize(7.5f).FontColor(Colors.Grey.Darken2));
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
            });
        }

        static void TituloFicha(ColumnDescriptor column, string titulo)
        {
            column.Item().PaddingTop(8).PaddingBottom(10).AlignCenter().Text(titulo).Bold().FontSize(16);
        }

        static void TituloSecao(ColumnDescriptor column, string titulo)
        {
            column.Item().PaddingTop(8).PaddingBottom(10).AlignCenter().Text(titulo).Bold().FontSize(14);
        }

        static void CampoLinha(ColumnDescriptor column, string label, string? value)
        {
            column.Item().Text(text =>
            {
                text.Span($"{label}: ").Bold();
                text.Span(string.IsNullOrWhiteSpace(value) ? "---" : value.Trim());
            });
            column.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
        }

        static void CampoCurto(RowDescriptor row, string label, string? value)
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text(text =>
                {
                    text.Span($"{label}: ").Bold();
                    text.Span(string.IsNullOrWhiteSpace(value) ? "---" : value.Trim());
                });
                column.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
            });
        }

        static void LinhaAssinatura(ColumnDescriptor column, string label)
        {
            column.Item().PaddingTop(12).Text($"{label}: ______________________________________________");
        }

        static string? ObterContacto(IEnumerable<Contacto> contactos, params string[] termos)
        {
            return contactos.FirstOrDefault(item =>
                termos.Any(termo => item.TipoContacto.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase)))?.Valor;
        }
    }

    private static byte[] GerarPdfPassePastoral(DocumentosEmitido doc, string urlValidacao, byte[] qrCodeBytes)
    {
        const string navy = "#071D3B";
        const string gold = "#D5A12C";
        const string red = "#9D1D32";
        var logoBytes = CarregarLogo();
        var funcao = doc.Pessoa.Funcao?.Nome ?? "PASTOR";
        var categoria = string.IsNullOrWhiteSpace(doc.Pessoa.Funcao?.Nome) ? "MINISTRO" : doc.Pessoa.Funcao!.Nome;
        var estrutura = doc.EstruturaIgreja?.Nome ?? doc.Comunidade.Nome;
        var municipio = doc.EstruturaIgreja?.Municipio ?? doc.Comunidade.Municipio;
        var dataValidade = doc.DataFim != default ? doc.DataFim : doc.DataEmissao.AddMonths(doc.ValidadeMeses);
        var fotoBytes = CarregarFotoPessoa(doc.Pessoa.FotoUrl);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(22);
                page.DefaultTextStyle(text => text.FontFamily("Arial").FontSize(9).FontColor(navy));
                page.Background().Background("#F2F2EC");

                page.Content().Column(column =>
                {
                    column.Spacing(10);
                    column.Item().AlignCenter().Text("PASSE DE IDENTIFICAÇÃO PASTORAL")
                        .Bold().FontSize(18).FontColor(navy);

                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Height(285).Element(card =>
                            DesenharPasseFrente(
                                card,
                                doc,
                                logoBytes,
                                fotoBytes,
                                categoria,
                                funcao,
                                estrutura,
                                dataValidade,
                                navy,
                                gold,
                                red));

                        row.ConstantItem(16);

                        row.RelativeItem().Height(285).Element(card =>
                            DesenharPasseVerso(card, doc, qrCodeBytes, urlValidacao, navy, gold));
                    });
                });
            });
        }).GeneratePdf();

        static void Campo(ColumnDescriptor column, string titulo, string? valor, string? cor = null)
        {
            column.Item().Row(row =>
            {
                row.ConstantItem(88).Text($"{titulo}:").Bold().FontSize(8).FontColor(Colors.Black);
                row.RelativeItem().Text(valor ?? "---").Bold().FontSize(8).FontColor(cor ?? Colors.Black);
            });
        }

        static string GerarFaixaDouradaGradiente()
        {
            return """
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 900 90" preserveAspectRatio="none">
                  <defs>
                    <linearGradient id="goldBand" x1="0%" y1="0%" x2="100%" y2="0%">
                      <stop offset="0%" stop-color="#F7E174"/>
                      <stop offset="35%" stop-color="#D5A12C"/>
                      <stop offset="65%" stop-color="#FFF0A3"/>
                      <stop offset="100%" stop-color="#B98318"/>
                    </linearGradient>
                  </defs>
                  <rect width="900" height="90" fill="url(#goldBand)"/>
                  <path d="M0 70 C180 40 300 95 480 58 C650 24 760 42 900 18 L900 90 L0 90 Z" fill="#ffffff" opacity="0.55"/>
                </svg>
                """;
        }

        static string GerarFundoDouradoGradiente()
        {
            return """
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 900 260" preserveAspectRatio="none">
                  <defs>
                    <linearGradient id="bodyGold" x1="0%" y1="0%" x2="100%" y2="0%">
                      <stop offset="0%" stop-color="#FFF7B2"/>
                      <stop offset="18%" stop-color="#EFD64E"/>
                      <stop offset="45%" stop-color="#D4A000"/>
                      <stop offset="72%" stop-color="#F6E688"/>
                      <stop offset="100%" stop-color="#FFFFFF"/>
                    </linearGradient>
                    <radialGradient id="softLight" cx="82%" cy="38%" r="65%">
                      <stop offset="0%" stop-color="#FFFFFF" stop-opacity="0.96"/>
                      <stop offset="50%" stop-color="#FFFFFF" stop-opacity="0.42"/>
                      <stop offset="100%" stop-color="#FFFFFF" stop-opacity="0"/>
                    </radialGradient>
                  </defs>
                  <rect width="900" height="260" fill="url(#bodyGold)"/>
                  <rect width="900" height="260" fill="url(#softLight)"/>
                  <path d="M0 32 C160 5 270 44 400 25 C570 0 700 42 900 18 L900 0 L0 0 Z" fill="#ffffff" opacity="0.42"/>
                </svg>
                """;
        }

        static void DesenharPasseFrente(
            IContainer container,
            DocumentosEmitido doc,
            byte[] logoBytes,
            byte[]? fotoBytes,
            string categoria,
            string funcao,
            string estrutura,
            DateTime dataValidade,
            string navy,
            string gold,
            string red)
        {
            container
                .Border(2)
                .BorderColor(navy)
                .CornerRadius(18)
                .Background(Colors.White)
                .Column(card =>
                {
                    card.Item().Padding(12).Row(header =>
                    {
                        header.ConstantItem(54).Height(54).Image(logoBytes).FitArea();
                        header.RelativeItem().PaddingLeft(10).Column(title =>
                        {
                            title.Item().Text("I.R.E.U.A").Bold().FontFamily("Times New Roman").FontSize(28).FontColor("#4179B5");
                            title.Item().Text("IGREJA DE REAVIVAMENTO ESPIRITUAL UNIDA DE ANGOLA").Bold().FontSize(7).FontColor("#4179B5");
                            title.Item().Text("DIÁRIO DA REPÚBLICA I Série nº 79/04/24").Bold().FontSize(7).FontColor(Colors.Black);
                        });
                    });

                    card.Item().Height(34).Layers(layer =>
                    {
                        layer.Layer().Svg(GerarFaixaDouradaGradiente());
                        layer.PrimaryLayer().AlignCenter().AlignMiddle()
                            .Text($"CREDENCIAL Nº {doc.NumeroDocumento.Replace(" ", "")}")
                            .Bold().FontSize(13).FontColor(red);
                    });

                    card.Item().Height(173).Layers(bodyLayer =>
                    {
                        bodyLayer.Layer().Svg(GerarFundoDouradoGradiente());
                        bodyLayer.PrimaryLayer().Padding(12).Row(data =>
                        {
                            data.RelativeItem().Column(fields =>
                            {
                                Campo(fields, "NOME", doc.Pessoa.Nome.ToUpperInvariant());
                                Campo(fields, "CATEGORIA", categoria.ToUpperInvariant());
                                Campo(fields, "MINISTÉRIO", estrutura.ToUpperInvariant());
                                Campo(fields, "CARGO", funcao.ToUpperInvariant());
                                Campo(fields, "DENOMINAÇÃO", "I.R.E.U.A");
                                Campo(fields, "EMITIDO EM", doc.DataEmissao.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
                                Campo(fields, "VÁLIDO ATÉ", dataValidade.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
                            });

                            data.ConstantItem(92).PaddingTop(4).Height(122).AlignTop().Border(1).BorderColor(Colors.Grey.Medium)
                                .Background(Colors.Grey.Lighten3)
                                .Element(photo =>
                                {
                                    if (fotoBytes is { Length: > 0 })
                                    {
                                        photo.Image(fotoBytes).FitArea();
                                    }
                                    else
                                    {
                                        photo.AlignCenter().AlignMiddle().Text("FOTO").Bold().FontSize(14).FontColor(Colors.Grey.Darken1);
                                    }
                                });
                        });
                    });
                });
        }

        static void DesenharPasseVerso(
            IContainer container,
            DocumentosEmitido doc,
            byte[] qrCodeBytes,
            string urlValidacao,
            string navy,
            string gold)
        {
            container
                .Border(2)
                .BorderColor(navy)
                .CornerRadius(18)
                .Background(Colors.White)
                .Padding(16)
                .Column(column =>
                {
                    column.Item().AlignCenter().Text("USO OFICIAL").Bold().FontSize(16).FontColor(navy);
                    column.Item().PaddingTop(10).Text("Pede-se às autoridades civis, policiais e militares que prestem maior atenção ao portador deste cartão em caso de necessidade.")
                        .Bold().FontSize(13).LineHeight(1.25f).FontColor(Colors.Black).AlignCenter();

                    column.Item().PaddingTop(10).Text($"Luanda, aos {doc.DataEmissao:dd/MM/yyyy}")
                        .Bold().FontSize(11).AlignCenter();

                    column.Item().PaddingTop(12).Row(row =>
                    {
                        row.ConstantItem(92).Image(qrCodeBytes).FitArea();
                        row.RelativeItem().PaddingLeft(12).Column(validation =>
                        {
                            validation.Item().Text("VALIDAÇÃO DIGITAL").Bold().FontSize(9).FontColor(navy);
                            validation.Item().Text(FormatarCodigoVerificacao(doc.CodigoValidacao)).Bold().FontSize(11).FontColor(gold);
                            validation.Item().Text(urlValidacao).FontSize(6).FontColor(Colors.Grey.Darken2);
                        });
                    });

                    column.Item().PaddingTop(14).AlignCenter().Text("____________________________");
                    column.Item().AlignCenter().Text(doc.AssinantePrincipal.Cargo.ToUpperInvariant()).Bold().FontSize(9);
                    column.Item().AlignCenter().Text(doc.AssinantePrincipal.Nome.ToUpperInvariant()).Bold().FontSize(9);
                });
        }
    }

    private static byte[] GerarPdfCertificado(DocumentosEmitido doc, string urlValidacao, byte[] qrCodeBytes)
    {
        const string navy = "#0B2447";
        const string gold = "#C79A32";
        var logoBytes = CarregarLogo();
        var cultura = CultureInfo.GetCultureInfo("pt-PT");
        var titulo = doc.Serie.Template.Nome.Trim().ToUpperInvariant();
        var subtitulo = ObterSubtituloCertificado(titulo);
        var municipio = doc.EstruturaIgreja?.Municipio ?? doc.Comunidade.Municipio;
        var estrutura = doc.EstruturaIgreja?.Nome ?? doc.Comunidade.Nome;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(28);
                page.DefaultTextStyle(text => text.FontFamily("Times New Roman").FontSize(13).FontColor(navy));
                page.Background().Background("#FCFAF4");

                page.Content()
                    .Border(2)
                    .BorderColor(gold)
                    .Padding(8)
                    .Border(1)
                    .BorderColor(navy)
                    .Padding(28)
                    .Column(column =>
                    {
                        column.Spacing(10);
                        column.Item().Row(header =>
                        {
                            header.ConstantItem(72).Image(logoBytes).FitArea();
                            header.RelativeItem().AlignMiddle().Column(title =>
                            {
                                title.Item().AlignCenter().Text("I.R.E.U.A").Bold().FontFamily("Times New Roman").FontSize(30).FontColor(navy);
                                title.Item().AlignCenter().Text("Igreja de Reavivamento Espiritual Unida de Angola")
                                    .Bold().FontSize(13).FontColor(navy);
                                title.Item().AlignCenter().Text("Decreto Executivo nº85/24 - Diário da República Série I, Nº79 de 29 de Abril de 2024")
                                    .Italic().FontSize(8).FontColor(Colors.Grey.Darken2);
                            });
                            header.ConstantItem(72).AlignCenter().AlignMiddle().Image(qrCodeBytes).FitArea();
                        });

                        column.Item().PaddingTop(6).LineHorizontal(1.5f).LineColor(gold);
                        column.Item().AlignCenter().Text(titulo).Bold().FontSize(26).FontColor(navy);
                        column.Item().AlignCenter().Text(subtitulo).Italic().FontSize(12).FontColor(gold);

                        column.Item().PaddingTop(8).AlignCenter().Text("Certifica-se que").Italic().FontSize(14);
                        column.Item().AlignCenter().Text(doc.Pessoa.Nome.ToUpperInvariant())
                            .Bold().FontSize(24).FontColor(Colors.Black);
                        column.Item().AlignCenter().Text($"BI Nº {doc.Pessoa.NumeroDocumento ?? "---"}")
                            .FontSize(11).FontColor(Colors.Grey.Darken2);

                        column.Item().PaddingHorizontal(22).Text(MontarTextoCertificado(doc, titulo, estrutura, municipio.Municipio1))
                            .Justify()
                            .LineHeight(1.25f)
                            .FontSize(13);

                        column.Item().PaddingHorizontal(22).Text(doc.ClausulaGarantiaAplicada)
                            .Justify()
                            .LineHeight(1.25f)
                            .FontSize(11);

                        column.Item().PaddingTop(2).AlignCenter().Text(
                            $"Emitido em Luanda, aos {doc.DataEmissao.ToString("dd", cultura)} de {doc.DataEmissao.ToString("MMMM", cultura)} de {doc.DataEmissao:yyyy}.")
                            .FontSize(11);

                        column.Item().PaddingTop(16).Row(signatures =>
                        {
                            signatures.RelativeItem().AlignCenter().Column(signature =>
                            {
                                signature.Item().AlignCenter().Text("____________________________");
                                signature.Item().AlignCenter().Text(doc.AssinantePrincipal.Cargo.ToUpperInvariant()).Bold().FontSize(10);
                                signature.Item().AlignCenter().Text(doc.AssinantePrincipal.Nome.ToUpperInvariant()).FontSize(9);
                            });

                            signatures.RelativeItem().AlignCenter().Column(signature =>
                            {
                                signature.Item().AlignCenter().Text("____________________________");
                                signature.Item().AlignCenter().Text(doc.AssinanteAuxiliar?.Cargo.ToUpperInvariant() ?? "SECRETARIA").Bold().FontSize(10);
                                signature.Item().AlignCenter().Text(doc.AssinanteAuxiliar?.Nome.ToUpperInvariant() ?? string.Empty).FontSize(9);
                            });
                        });

                        column.Item().PaddingTop(6).Text($"Código de validação: {FormatarCodigoVerificacao(doc.CodigoValidacao)} | {urlValidacao}")
                            .AlignCenter().FontSize(7).FontColor(Colors.Grey.Darken1);
                    });
            });
        }).GeneratePdf();
    }

    private static string ObterSubtituloCertificado(string titulo)
    {
        if (titulo.Contains("CRIAN", StringComparison.OrdinalIgnoreCase)) return "Apresentação e bênção de criança";
        if (titulo.Contains("CONSAGRA", StringComparison.OrdinalIgnoreCase)) return "Reconhecimento e consagração ministerial";
        if (titulo.Contains("BATIS", StringComparison.OrdinalIgnoreCase)) return "Confissão pública de fé";
        if (titulo.Contains("CASAMENTO", StringComparison.OrdinalIgnoreCase)) return "Bênção matrimonial";
        return "Documento oficial emitido pela I.R.E.U.A";
    }

    private static string MontarTextoCertificado(
        DocumentosEmitido doc,
        string titulo,
        string estrutura,
        string? municipio)
    {
        var nome = doc.Pessoa.Nome.ToUpperInvariant();
        var local = $"{estrutura}, Município de {municipio ?? "---"}, Bairro {doc.Bairro}";

        if (titulo.Contains("CRIAN", StringComparison.OrdinalIgnoreCase))
        {
            return $"foi apresentado(a) perante Deus e a Igreja em culto público realizado na {local}. Este acto representa gratidão a Deus pela vida de {nome} e compromisso espiritual da família com a orientação cristã.";
        }

        if (titulo.Contains("CONSAGRA", StringComparison.OrdinalIgnoreCase))
        {
            return $"foi consagrado(a) para o exercício do ministério pastoral na I.R.E.U.A, ficando reconhecido(a) para servir com fidelidade, zelo e responsabilidade na {local}.";
        }

        if (titulo.Contains("BATIS", StringComparison.OrdinalIgnoreCase))
        {
            return $"recebeu o batismo em nome da fé cristã, confessando publicamente o seu compromisso com Deus e com a comunhão da Igreja, em cerimónia realizada na {local}.";
        }

        if (titulo.Contains("CASAMENTO", StringComparison.OrdinalIgnoreCase))
        {
            return $"participou na celebração e bênção matrimonial realizada perante Deus e a Igreja, sob orientação pastoral da I.R.E.U.A, na {local}.";
        }

        return $"encontra-se reconhecido(a) pela I.R.E.U.A no âmbito da {local}, conforme os registos existentes no sistema de gestão da Igreja.";
    }

    private static byte[] GerarPdfCredencial(
        CredencialResultadoDto credencial,
        string nomeAssinante,
        string cargoAssinante,
        byte[] qrCodeBytes)
    {
        const string navy = "#071D3B";
        const string gold = "#C89B3C";
        const string green = "#27713A";
        var logoBytes = CarregarLogo();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(12);
                page.DefaultTextStyle(text => text.FontFamily("Arial").FontSize(10).FontColor(navy));
                page.Background().Background(navy);

                page.Header()
                    .Height(72)
                    .BorderTop(2)
                    .BorderLeft(2)
                    .BorderRight(2)
                    .BorderColor(gold)
                    .Background(navy)
                    .PaddingHorizontal(18)
                    .Row(row =>
                    {
                        row.ConstantItem(62).Padding(5).Background(Colors.White).Image(logoBytes).FitArea();
                        row.RelativeItem().PaddingLeft(18).AlignMiddle().Column(column =>
                        {
                            column.Item().AlignCenter().Text(credencial.IgrejaNome).Bold().FontFamily("Times New Roman").FontSize(20).FontColor(Colors.White);
                            if (!string.IsNullOrWhiteSpace(credencial.Lema))
                            {
                                column.Item().PaddingTop(3).AlignCenter().Text(credencial.Lema!.ToUpperInvariant()).Bold().FontSize(10).FontColor(gold);
                            }
                        });
                    });

                page.Content()
                    .BorderLeft(2)
                    .BorderRight(2)
                    .BorderColor(gold)
                    .Background(Colors.White)
                    .Padding(14)
                    .Column(column =>
                    {
                        column.Item().AlignCenter().Text("CREDENCIAL DE IDENTIFICAÇÃO").Bold().FontSize(22).FontColor(navy);
                        column.Item().PaddingTop(4).PaddingBottom(10).AlignCenter()
                            .Background(navy).CornerRadius(10).PaddingVertical(4).PaddingHorizontal(18)
                            .Text(credencial.Tipo == "COMUNIDADE"
                                ? "ESTA COMUNIDADE É OFICIALMENTE RECONHECIDA PELA I.R.E.U.A"
                                : "ESTA ESTRUTURA É OFICIALMENTE RECONHECIDA PELA I.R.E.U.A")
                            .Bold().FontSize(8.5f).FontColor(Colors.White);

                        column.Item().Row(body =>
                        {
                            body.RelativeItem(3).PaddingRight(16).Column(dados =>
                            {
                                void Campo(string icone, string titulo, string? valor, string? cor = null)
                                {
                                    dados.Item().MinHeight(25).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Row(campo =>
                                    {
                                        campo.ConstantItem(24).Height(24).AlignMiddle().Background(navy).CornerRadius(12).Padding(4)
                                            .Svg(GerarIconeCredencial(icone));
                                        campo.ConstantItem(112).PaddingLeft(8).AlignMiddle().Text(titulo).Bold().FontSize(9.2f).FontColor(navy);
                                        campo.ConstantItem(8).AlignMiddle().Text("|").Bold().FontColor(gold);
                                        campo.RelativeItem().AlignMiddle().Text(valor ?? "---").FontSize(10.5f).FontColor(cor ?? navy);
                                    });
                                }

                                Campo("users", "TIPO", credencial.Tipo);
                                Campo("hash", "CÓDIGO", credencial.Codigo);
                                Campo("shield", "CREDENCIAL", credencial.CodigoCredencial);
                                Campo("church", "NOME", credencial.Nome);
                                Campo("user", "LÍDER RESPONSÁVEL", credencial.LiderResponsavel);
                                Campo("map", "PROVÍNCIA", credencial.Provincia);
                                Campo("building", "MUNICÍPIO", credencial.Municipio);
                                Campo("pin", "ENDEREÇO", credencial.Endereco);
                                Campo("check", "ESTADO", credencial.Estado, credencial.Estado == "ATIVA" ? green : Colors.Red.Darken2);
                                Campo("calendar", "DATA DE EMISSÃO", credencial.DataEmissao.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
                                Campo("calendar-check", "DATA DE VALIDADE", credencial.DataValidade.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
                            });

                            body.RelativeItem(2).Column(lateral =>
                            {
                                lateral.Item().CornerRadius(10).Border(1.5f).BorderColor(navy).Padding(10).Column(validation =>
                                {
                                    validation.Item().AlignCenter().Background(navy).CornerRadius(10).PaddingVertical(4).PaddingHorizontal(12)
                                        .Text("VALIDAÇÃO OFICIAL").Bold().FontSize(11).FontColor(Colors.White);
                                    validation.Item().PaddingTop(7).AlignCenter().Text("Escaneie o QR Code para validar esta credencial no sistema da Igreja.")
                                        .AlignCenter().FontSize(8.5f);
                                    validation.Item().PaddingTop(8).Height(112).AlignCenter().Image(qrCodeBytes).FitArea();
                                    validation.Item().PaddingTop(5).AlignCenter().Text("CÓDIGO DE VERIFICAÇÃO").Bold().FontSize(8);
                                    validation.Item().AlignCenter().Text(credencial.CodigoVerificacao).Bold().FontSize(10).FontColor(navy);
                                });

                                lateral.Item().PaddingTop(32).AlignCenter().Column(assinatura =>
                                {
                                    assinatura.Item().AlignCenter().Text("____________________________");
                                    assinatura.Item().AlignCenter().Text(nomeAssinante).Bold().FontSize(8.5f);
                                    assinatura.Item().AlignCenter().Text(cargoAssinante).FontSize(7.5f);
                                });
                            });
                        });
                    });

                page.Footer()
                    .Height(68)
                    .BorderBottom(2)
                    .BorderLeft(2)
                    .BorderRight(2)
                    .BorderColor(gold)
                    .Background(navy)
                    .PaddingHorizontal(18)
                    .Row(row =>
                    {
                        row.RelativeItem(3).AlignMiddle().Column(mensagem =>
                        {
                            mensagem.Item().Text(credencial.Observacao ?? "Esta credencial identifica oficialmente esta comunidade no sistema da I.R.E.U.A.")
                                .Bold().FontSize(7.8f).FontColor(gold);
                            mensagem.Item().PaddingTop(4).Text("EM CASO DE DÚVIDA, ENTRE EM CONTACTO COM A SEDE DA IGREJA.")
                                .Bold().FontSize(7.8f).FontColor(Colors.White);
                        });
                        row.RelativeItem(2).AlignMiddle().Column(contactos =>
                        {
                            if (!string.IsNullOrWhiteSpace(credencial.Website))
                            {
                                contactos.Item().Row(site =>
                                {
                                    site.ConstantItem(15).Height(15).Padding(1).Svg(GerarIconeCredencial("globe"));
                                    site.RelativeItem().PaddingLeft(5).AlignMiddle().Text(credencial.Website!).Bold().FontSize(8.5f).FontColor(Colors.White);
                                });
                            }
                            if (!string.IsNullOrWhiteSpace(credencial.Telefone))
                            {
                                contactos.Item().PaddingTop(3).Row(telefone =>
                                {
                                    telefone.ConstantItem(15).Height(15).Padding(1).Svg(GerarIconeCredencial("phone"));
                                    telefone.RelativeItem().PaddingLeft(5).AlignMiddle().Text(credencial.Telefone!).Bold().FontSize(8.5f).FontColor(gold);
                                });
                            }
                        });
                        row.RelativeItem().AlignMiddle().AlignRight().Text("DEUS É FIEL").Bold().FontFamily("Times New Roman").FontSize(11).FontColor(gold);
                    });
            });
        }).GeneratePdf();
    }

    private static string GerarIconeCredencial(string icone)
    {
        var conteudo = icone switch
        {
            "users" => "<path d='M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2'/><circle cx='9' cy='7' r='4'/><path d='M22 21v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75'/>",
            "hash" => "<line x1='4' x2='20' y1='9' y2='9'/><line x1='4' x2='20' y1='15' y2='15'/><line x1='10' x2='8' y1='3' y2='21'/><line x1='16' x2='14' y1='3' y2='21'/>",
            "shield" => "<path d='M20 13c0 5-3.5 7.5-8 9-4.5-1.5-8-4-8-9V5l8-3 8 3z'/><path d='m9 12 2 2 4-4'/>",
            "church" => "<path d='M10 9h4M12 7v5M3 21h18M5 21V10l7-5 7 5v11M9 21v-5h6v5'/>",
            "user" => "<circle cx='12' cy='7' r='4'/><path d='M4 21a8 8 0 0 1 16 0'/>",
            "pin" => "<path d='M20 10c0 5-8 12-8 12S4 15 4 10a8 8 0 1 1 16 0z'/><circle cx='12' cy='10' r='2.5'/>",
            "map" => "<polygon points='3 6 8 3 16 6 21 3 21 18 16 21 8 18 3 21 3 6'/><line x1='8' x2='8' y1='3' y2='18'/><line x1='16' x2='16' y1='6' y2='21'/>",
            "building" => "<rect x='4' y='3' width='16' height='18'/><path d='M9 21v-4h6v4M8 7h1M12 7h1M16 7h1M8 11h1M12 11h1M16 11h1'/>",
            "check" => "<circle cx='12' cy='12' r='9'/><path d='m8 12 3 3 5-6'/>",
            "calendar" => "<rect x='3' y='5' width='18' height='16' rx='2'/><line x1='16' x2='16' y1='3' y2='7'/><line x1='8' x2='8' y1='3' y2='7'/><line x1='3' x2='21' y1='10' y2='10'/>",
            "calendar-check" => "<rect x='3' y='5' width='18' height='16' rx='2'/><line x1='16' x2='16' y1='3' y2='7'/><line x1='8' x2='8' y1='3' y2='7'/><line x1='3' x2='21' y1='10' y2='10'/><path d='m8 16 2 2 5-5'/>",
            "globe" => "<circle cx='12' cy='12' r='9'/><line x1='3' x2='21' y1='12' y2='12'/><path d='M12 3a14 14 0 0 1 0 18M12 3a14 14 0 0 0 0 18'/>",
            "phone" => "<path d='M22 16.92v3a2 2 0 0 1-2.18 2 19.8 19.8 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6A19.8 19.8 0 0 1 2.12 4.18 2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72c.13.96.36 1.9.69 2.8a2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45c.91.33 1.85.56 2.81.69A2 2 0 0 1 22 16.92z'/>",
            _ => "<circle cx='12' cy='12' r='8'/>"
        };

        return $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' fill='none' stroke='white' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'>{conteudo}</svg>";
    }

    private static byte[] CarregarLogo()
    {
        const string resourceName = "IREUA.Infrastructure.Assets.ireua_logo.png";
        using var stream = typeof(DocumentoService).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("O recurso do logotipo da I.R.E.U.A não foi encontrado.");
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }

    private static byte[]? CarregarFotoPessoa(string? fotoUrl)
    {
        if (string.IsNullOrWhiteSpace(fotoUrl))
        {
            return null;
        }

        if (Uri.TryCreate(fotoUrl, UriKind.Absolute, out var uri) && !uri.IsFile)
        {
            return null;
        }

        var relativePath = fotoUrl.Trim().Replace('\\', Path.DirectorySeparatorChar).TrimStart('/', '\\');
        var candidates = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath),
            Path.Combine(AppContext.BaseDirectory, "wwwroot", relativePath),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "wwwroot", relativePath))
        };

        foreach (var candidate in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (File.Exists(candidate))
            {
                return File.ReadAllBytes(candidate);
            }
        }

        return null;
    }

    private static string MontarCargoAssinante(AssinantesDocumento assinante)
    {
        return string.IsNullOrWhiteSpace(assinante.TituloEclesiastico)
            ? assinante.Cargo
            : $"{assinante.TituloEclesiastico} / {assinante.Cargo}";
    }

    private static string GerarSiglaDocumento(string? nomeTemplate)
    {
        if (string.IsNullOrWhiteSpace(nomeTemplate))
        {
            return "DOC";
        }

        var partes = nomeTemplate.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var sigla = string.Concat(partes.Select(p => char.ToUpperInvariant(p[0])));

        if (string.IsNullOrWhiteSpace(sigla))
        {
            return "DOC";
        }

        return sigla.Length > 5 ? sigla[..5] : sigla;
    }
}
