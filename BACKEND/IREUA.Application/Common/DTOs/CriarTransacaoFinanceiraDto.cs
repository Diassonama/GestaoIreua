namespace IREUA.Application.Common.DTOs;

public sealed record CriarTransacaoFinanceiraDto(
    int ComunidadeId,
    decimal Valor,
    string Descricao,
    int UtilizadorId,
    int TipoTransacaoId,
    int FormaPagamentoId,
    int? DocumentoEmitidoId,
    int? CotaMensalId
);