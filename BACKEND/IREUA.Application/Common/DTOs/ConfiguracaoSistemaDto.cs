namespace IREUA.Application.Common.DTOs;

public sealed record ConfiguracaoSistemaDto(
    int Id,
    int AnoExercicio,
    int RegistosPorPagina,
    string TipoReciboPadrao,
    decimal ValorCotaMensalPadrao,
    int DiaVencimentoCota,
    DateTime DataUltimaModificacao
);

public sealed record SerieDocumentoResumoDto(
    int Id,
    int TemplateId,
    string TemplateNome,
    string SiglaDoc,
    string Serie,
    int Ano,
    int Numerador,
    DateTime? DataUltimoDoc,
    bool Ativa
);

public sealed record SerieFinanceiraResumoDto(
    int Id,
    string TipoDocumento,
    int Ano,
    int UltimoNumero
);

public sealed record SeriesConfiguracaoResumoDto(
    IReadOnlyCollection<SerieDocumentoResumoDto> Documentos,
    IReadOnlyCollection<SerieFinanceiraResumoDto> Financeiras
);

public sealed record ReiniciarSeriesDto(
    int Ano,
    bool ReiniciarDocumentos,
    bool ReiniciarFinanceiras,
    int? TemplateId,
    string? TipoDocumento,
    int NovoNumero
);

public sealed record ReiniciarSeriesResultadoDto(
    int SeriesDocumentosReiniciadas,
    int SeriesFinanceirasReiniciadas
);
