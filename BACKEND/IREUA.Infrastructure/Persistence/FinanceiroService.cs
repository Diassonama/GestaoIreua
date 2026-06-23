using System.Data;
using System.Globalization;
using IREUA.Application.Abstractions.Services;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace IREUA.Infrastructure.Persistence;

public sealed class FinanceiroService : IFinanceiroService
{
    private const string TipoReciboCota = "RECIBO_COTA";

    private readonly IREUADbContext _context;

    public FinanceiroService(IREUADbContext context)
    {
        _context = context;
    }

    public async Task<PagamentoCotaResultadoDto> PagarCotaMensalAsync(
        EfetuarPagamentoCotaDto dto,
        int utilizadorId,
        int? comunidadePermitidaId,
        CancellationToken cancellationToken = default)
    {
        if (dto.ValorPago <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dto.ValorPago), "O valor do pagamento deve ser superior a zero.");
        }

        if (utilizadorId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(utilizadorId));
        }

        var strategy = _context.Database.CreateExecutionStrategy();
        PagamentoCotaResultadoDto? resultado = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            try
            {
                var cota = await _context.CotasMensaisComunidades
                    .FromSqlInterpolated($"""
                        SELECT * FROM CotasMensaisComunidade WITH (UPDLOCK, HOLDLOCK)
                        WHERE Id = {dto.CotaId}
                        """)
                    .SingleOrDefaultAsync(cancellationToken)
                    ?? throw new InvalidOperationException("Registo de cota mensal não encontrado.");

                if (comunidadePermitidaId.HasValue && cota.ComunidadeId != comunidadePermitidaId.Value)
                {
                    throw new UnauthorizedAccessException("Não tem permissão para liquidar cotas de outra comunidade.");
                }

                if (string.Equals(cota.StatusPagamento, "PAGO", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Esta cota já se encontra totalmente paga.");
                }

                var saldoEmDivida = cota.ValorObrigatorio - cota.ValorPago;
                if (dto.ValorPago > saldoEmDivida)
                {
                    throw new InvalidOperationException($"O pagamento excede o saldo em dívida de {saldoEmDivida:N2}.");
                }

                var tipoTransacao = await _context.TiposTransacaos
                    .AsNoTracking()
                    .SingleOrDefaultAsync(
                        tipo => tipo.Id == dto.TipoTransacaoId && tipo.IsActive,
                        cancellationToken)
                    ?? throw new InvalidOperationException("Tipo de transação não encontrado ou inativo.");

                if (!string.Equals(tipoTransacao.Codigo, "COTA_MENSAL", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("O tipo de transação informado não corresponde a pagamento de cota mensal.");
                }

                var formaPagamentoExiste = await _context.FormasPagamentos
                    .AsNoTracking()
                    .AnyAsync(forma => forma.Id == dto.FormaPagamentoId, cancellationToken);

                if (!formaPagamentoExiste)
                {
                    throw new InvalidOperationException("Forma de pagamento não encontrada.");
                }

                var utilizadorExiste = await _context.Users
                    .AsNoTracking()
                    .AnyAsync(utilizador => utilizador.Id == utilizadorId && utilizador.IsActive, cancellationToken);

                if (!utilizadorExiste)
                {
                    throw new InvalidOperationException("Utilizador responsável pelo pagamento não encontrado ou inativo.");
                }

                var totalPago = cota.ValorPago + dto.ValorPago;
                string? numeroRecibo = cota.NumeroRecibo;

                if (totalPago >= cota.ValorObrigatorio && string.IsNullOrWhiteSpace(numeroRecibo))
                {
                    var serie = await _context.SeriesFinanceiras
                        .FromSqlInterpolated($"""
                            SELECT * FROM SeriesFinanceiras WITH (UPDLOCK, HOLDLOCK)
                            WHERE TipoDocumento = {TipoReciboCota} AND Ano = {cota.Ano}
                            """)
                        .SingleOrDefaultAsync(cancellationToken)
                        ?? throw new InvalidOperationException(
                            $"Série de recibos de cota para o ano {cota.Ano} não foi configurada.");

                    serie.AvancarNumero();
                    numeroRecibo = $"RC-COTA {serie.UltimoNumero:000}/{cota.Ano}";
                }

                var dataPagamento = DateTime.UtcNow;
                cota.RegistrarPagamento(totalPago, dataPagamento, cota.NumeroFatura, numeroRecibo);

                var transacao = new TransacoesFinanceira(
                    cota.ComunidadeId,
                    dto.ValorPago,
                    $"Pagamento de cota mensal referente ao período {cota.Mes:00}/{cota.Ano}",
                    utilizadorId,
                    dto.TipoTransacaoId,
                    dto.FormaPagamentoId,
                    cotaMensalId: cota.Id);

                await _context.TransacoesFinanceiras.AddAsync(transacao, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                resultado = new PagamentoCotaResultadoDto(
                    cota.Id,
                    transacao.Id,
                    dto.ValorPago,
                    cota.ValorPago,
                    cota.ValorObrigatorio,
                    cota.StatusPagamento,
                    cota.NumeroRecibo);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });

        return resultado
            ?? throw new InvalidOperationException("Não foi possível concluir o pagamento da cota.");
    }

    public async Task<PagamentoDocumentoResultadoDto> PagarDocumentoAsync(
        EfetuarPagamentoDocumentoDto dto,
        int utilizadorId,
        int? comunidadePermitidaId,
        CancellationToken cancellationToken = default)
    {
        if (dto.DocumentoId <= 0) throw new ArgumentOutOfRangeException(nameof(dto.DocumentoId));
        if (dto.FormaPagamentoId <= 0) throw new ArgumentOutOfRangeException(nameof(dto.FormaPagamentoId));
        if (utilizadorId <= 0) throw new ArgumentOutOfRangeException(nameof(utilizadorId));

        var strategy = _context.Database.CreateExecutionStrategy();
        PagamentoDocumentoResultadoDto? resultado = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

            try
            {
                var documento = await _context.DocumentosEmitidos
                    .FromSqlInterpolated($"""
                        SELECT * FROM DocumentosEmitidos WITH (UPDLOCK, HOLDLOCK)
                        WHERE Id = {dto.DocumentoId}
                        """)
                    .SingleOrDefaultAsync(cancellationToken)
                    ?? throw new InvalidOperationException("Documento emitido não encontrado.");

                if (comunidadePermitidaId.HasValue && documento.ComunidadeId != comunidadePermitidaId.Value)
                {
                    throw new UnauthorizedAccessException("Não tem permissão para pagar documentos de outra comunidade.");
                }

                var jaPago = await _context.TransacoesFinanceiras
                    .AnyAsync(item => item.DocumentoEmitidoId == documento.Id, cancellationToken);
                if (jaPago)
                {
                    throw new InvalidOperationException("Este documento já possui pagamento registado.");
                }

                var templateId = await _context.SeriesDocumentos
                    .Where(serie => serie.Id == documento.SerieId)
                    .Select(serie => serie.TemplateId)
                    .SingleAsync(cancellationToken);

                var valor = await _context.PrecosDocumentos
                    .Where(preco => preco.TemplateId == templateId)
                    .Select(preco => preco.ValorEmissao)
                    .SingleOrDefaultAsync(cancellationToken);
                if (valor <= 0)
                {
                    throw new InvalidOperationException("O template não possui um preço de emissão válido configurado.");
                }

                var tipoTransacaoId = await _context.TiposTransacaos
                    .Where(tipo => tipo.Codigo == "TAXA_DOCUMENTO" && tipo.IsActive)
                    .Select(tipo => tipo.Id)
                    .SingleOrDefaultAsync(cancellationToken);
                if (tipoTransacaoId <= 0)
                {
                    throw new InvalidOperationException("O tipo de transação TAXA_DOCUMENTO não está configurado.");
                }

                var formaPagamentoExiste = await _context.FormasPagamentos
                    .AnyAsync(
                        forma => forma.Id == dto.FormaPagamentoId && forma.IsActive,
                        cancellationToken);
                if (!formaPagamentoExiste)
                {
                    throw new InvalidOperationException("Forma de pagamento não encontrada ou inativa.");
                }

                var utilizadorExiste = await _context.Users
                    .AnyAsync(
                        utilizador => utilizador.Id == utilizadorId && utilizador.IsActive,
                        cancellationToken);
                if (!utilizadorExiste)
                {
                    throw new InvalidOperationException("Utilizador responsável pelo pagamento não encontrado ou inativo.");
                }

                var transacao = new TransacoesFinanceira(
                    documento.ComunidadeId,
                    valor,
                    $"Pagamento da emissão do documento {documento.NumeroDocumento}",
                    utilizadorId,
                    tipoTransacaoId,
                    dto.FormaPagamentoId,
                    documentoEmitidoId: documento.Id);

                await _context.TransacoesFinanceiras.AddAsync(transacao, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                resultado = new PagamentoDocumentoResultadoDto(documento.Id, transacao.Id, valor);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });

        return resultado ?? throw new InvalidOperationException("Não foi possível concluir o pagamento do documento.");
    }

    public async Task<ReciboCotaPdfResultadoDto> GerarReciboCotaAsync(
        int transacaoId,
        int? comunidadePermitidaId,
        CancellationToken cancellationToken = default)
    {
        if (transacaoId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(transacaoId));
        }

        var transacao = await _context.TransacoesFinanceiras
            .AsNoTracking()
            .Include(item => item.Comunidade)
            .Include(item => item.CotaMensal)
            .Include(item => item.FormaPagamento)
            .Include(item => item.Utilizador)
            .SingleOrDefaultAsync(item => item.Id == transacaoId, cancellationToken)
            ?? throw new InvalidOperationException("Movimento financeiro não encontrado.");

        var cota = transacao.CotaMensal
            ?? throw new InvalidOperationException("O movimento informado não corresponde a um pagamento de cota.");
        if (comunidadePermitidaId.HasValue && transacao.ComunidadeId != comunidadePermitidaId.Value)
        {
            throw new UnauthorizedAccessException("Não tem permissão para consultar recibos de outra comunidade.");
        }

        var ultimaTransacaoId = await _context.TransacoesFinanceiras
            .AsNoTracking()
            .Where(item => item.CotaMensalId == cota.Id)
            .MaxAsync(item => item.Id, cancellationToken);
        var numeroRecibo = transacao.Id == ultimaTransacaoId && !string.IsNullOrWhiteSpace(cota.NumeroRecibo)
            ? cota.NumeroRecibo!
            : $"RC-PAG {transacao.Id:000000}/{cota.Ano}";

        var pdf = GerarPdfReciboCota(
            numeroRecibo,
            transacao.Comunidade.Nome,
            cota,
            transacao.Valor,
            transacao.DataRegisto,
            transacao.FormaPagamento.Nome,
            transacao.Utilizador.Name);
        var nomeFicheiro = $"recibo-cota-{numeroRecibo.Replace('/', '-').Replace(' ', '-').ToLowerInvariant()}.pdf";
        return new ReciboCotaPdfResultadoDto(nomeFicheiro, pdf);
    }

    private static byte[] GerarPdfReciboCota(
        string numeroRecibo,
        string comunidade,
        CotasMensaisComunidade cota,
        decimal valorOperacao,
        DateTime dataRegisto,
        string formaPagamento,
        string operador)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        const string navy = "#071D3B";
        const string gold = "#C89B3C";
        var logo = CarregarLogo();

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(24);
                page.DefaultTextStyle(style => style.FontFamily("Arial").FontSize(9).FontColor(navy));
                page.Header().BorderBottom(2).BorderColor(gold).PaddingBottom(12).Row(row =>
                {
                    row.ConstantItem(58).Height(58).Image(logo).FitArea();
                    row.RelativeItem().PaddingLeft(14).AlignMiddle().Column(header =>
                    {
                        header.Item().Text("I.R.E.U.A").Bold().FontFamily("Times New Roman").FontSize(21);
                        header.Item().Text("Igreja de Reavivamento Espiritual Unida de Angola").Bold().FontSize(8);
                    });
                });

                page.Content().PaddingTop(20).Column(content =>
                {
                    content.Item().AlignCenter().Text("RECIBO DE PAGAMENTO DE COTA").Bold().FontSize(15);
                    content.Item().PaddingTop(5).AlignCenter().Text(numeroRecibo).Bold().FontSize(10).FontColor(gold);
                    content.Item().PaddingTop(22).Border(1).BorderColor(Colors.Grey.Lighten2).CornerRadius(6).Padding(14).Column(details =>
                    {
                        void Linha(string titulo, string valor)
                        {
                            details.Item().PaddingVertical(4).Row(row =>
                            {
                                row.ConstantItem(115).Text(titulo).Bold();
                                row.RelativeItem().Text(valor);
                            });
                        }

                        Linha("Comunidade", comunidade);
                        Linha("Período da cota", $"{cota.Mes:00}/{cota.Ano}");
                        Linha("Número da fatura", cota.NumeroFatura ?? "Não informado");
                        var cultura = CultureInfo.GetCultureInfo("pt-AO");
                        Linha("Valor recebido", $"{valorOperacao.ToString("N2", cultura)} Kz");
                        Linha("Total pago da cota", $"{cota.ValorPago.ToString("N2", cultura)} Kz");
                        Linha("Saldo em dívida", $"{Math.Max(0, cota.ValorObrigatorio - cota.ValorPago).ToString("N2", cultura)} Kz");
                        Linha("Forma de pagamento", formaPagamento);
                        Linha("Data do pagamento", dataRegisto.AddHours(1).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
                        Linha("Estado", cota.StatusPagamento);
                    });

                    content.Item().PaddingTop(28).AlignCenter().Width(210).Column(signature =>
                    {
                        signature.Item().BorderBottom(1).BorderColor(navy).Height(18);
                        signature.Item().PaddingTop(5).AlignCenter().Text("TESOURARIA / CAIXA").Bold().FontSize(8);
                        signature.Item().AlignCenter().Text($"Registado por {operador}").FontSize(7).FontColor(Colors.Grey.Darken1);
                    });
                });

                page.Footer().BorderTop(1).BorderColor(gold).PaddingTop(8).AlignCenter()
                    .Text("Documento emitido eletronicamente pelo Sistema de Gestão I.R.E.U.A.")
                    .FontSize(7).FontColor(Colors.Grey.Darken1);
            });
        }).GeneratePdf();
    }

    private static byte[] CarregarLogo()
    {
        const string resourceName = "IREUA.Infrastructure.Assets.ireua_logo.png";
        using var stream = typeof(FinanceiroService).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("O recurso do logotipo da I.R.E.U.A não foi encontrado.");
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }
}
