namespace IREUA.Application.Common.DTOs;

public sealed record PagamentoDocumentoResultadoDto(
    int DocumentoId,
    int TransacaoId,
    decimal ValorPago
);
