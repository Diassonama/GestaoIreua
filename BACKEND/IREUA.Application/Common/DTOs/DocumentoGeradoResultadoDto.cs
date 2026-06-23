namespace IREUA.Application.Common.DTOs;

public sealed record DocumentoGeradoResultadoDto(
    int DocumentoId,
    string NumeroDocumento,
    Guid CodigoValidacao,
    string UrlValidacao,
    string UrlPdf,
    string TextoCompleto,
    string QrCodeBase64
);
