namespace IREUA.Application.Common.DTOs;

public sealed record ReciboCotaPdfResultadoDto(
    string FileName,
    byte[] PdfBytes
);
