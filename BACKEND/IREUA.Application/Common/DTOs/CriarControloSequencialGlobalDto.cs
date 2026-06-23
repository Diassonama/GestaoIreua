namespace IREUA.Application.Common.DTOs;

public sealed record CriarControloSequencialGlobalDto(
    string Chave,
    int UltimoNumero
);