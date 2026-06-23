using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class TransacoesFinanceira
{
    public int Id { get; private set; }

    public int ComunidadeId { get; private set; }

    public decimal Valor { get; private set; }

    public DateTime DataRegisto { get; private set; }

    public int? DocumentoEmitidoId { get; private set; }

    public int? CotaMensalId { get; private set; }

    public string Descricao { get; private set; } = null!;

    public int UtilizadorId { get; private set; }

    public int TipoTransacaoId { get; private set; }

    public int FormaPagamentoId { get; private set; }

    public virtual Comunidade Comunidade { get; private set; } = null!;

    public virtual CotasMensaisComunidade? CotaMensal { get; private set; }

    public virtual DocumentosEmitido? DocumentoEmitido { get; private set; }

    public virtual FormasPagamento FormaPagamento { get; private set; } = null!;

    public virtual User Utilizador { get; private set; } = null!;

    private TransacoesFinanceira()
    {
    }

    public TransacoesFinanceira(
        int comunidadeId,
        decimal valor,
        string descricao,
        int utilizadorId,
        int tipoTransacaoId,
        int formaPagamentoId,
        int? documentoEmitidoId = null,
        int? cotaMensalId = null)
    {
        if (comunidadeId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        }

        if (valor <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(valor));
        }

        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ArgumentException("A descricao da transacao e obrigatoria.", nameof(descricao));
        }

        if (utilizadorId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(utilizadorId));
        }

        if (tipoTransacaoId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tipoTransacaoId));
        }

        if (formaPagamentoId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(formaPagamentoId));
        }

        ComunidadeId = comunidadeId;
        Valor = valor;
        Descricao = descricao.Trim();
        UtilizadorId = utilizadorId;
        TipoTransacaoId = tipoTransacaoId;
        FormaPagamentoId = formaPagamentoId;
        DocumentoEmitidoId = documentoEmitidoId;
        CotaMensalId = cotaMensalId;
        DataRegisto = DateTime.UtcNow;
    }

    public void AlterarDescricao(string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ArgumentException("A descricao da transacao e obrigatoria.", nameof(descricao));
        }

        Descricao = descricao.Trim();
    }
}
