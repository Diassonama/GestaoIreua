namespace IREUA.Application.Common.DTOs;

public sealed record DocumentoPdfResultadoDto(
    string FileName,
    byte[] Content
);
