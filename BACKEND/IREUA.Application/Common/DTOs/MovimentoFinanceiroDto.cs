namespace IREUA.Application.Common.DTOs;

public sealed record MovimentoFinanceiroDto(
    int TransacaoId,
    int ComunidadeId,
    string ComunidadeNome,
    string TipoTransacao,
    decimal Valor,
    DateTime DataRegisto,
    string Descricao,
    string OperadorNome,
    string FormaPagamento
);
