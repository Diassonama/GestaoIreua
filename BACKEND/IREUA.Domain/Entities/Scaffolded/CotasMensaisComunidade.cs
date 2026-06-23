using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class CotasMensaisComunidade
{
    public int Id { get; private set; }

    public int ComunidadeId { get; private set; }

    public int Mes { get; private set; }

    public int Ano { get; private set; }

    public decimal ValorObrigatorio { get; private set; }

    public decimal ValorPago { get; private set; }

    public DateTime? DataPagamento { get; private set; }

    public DateOnly DataVencimento { get; private set; }

    public string? NumeroFatura { get; private set; }

    public string? NumeroRecibo { get; private set; }

    public string StatusPagamento { get; private set; } = null!;

    public virtual Comunidade Comunidade { get; private set; } = null!;

    public virtual ICollection<TransacoesFinanceira> TransacoesFinanceiras { get; private set; } = new List<TransacoesFinanceira>();

    private CotasMensaisComunidade()
    {
    }

    public CotasMensaisComunidade(int comunidadeId, int mes, int ano, decimal valorObrigatorio, DateOnly dataVencimento)
    {
        if (comunidadeId <= 0) throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        if (mes < 1 || mes > 12) throw new ArgumentOutOfRangeException(nameof(mes));
        if (ano < 1900) throw new ArgumentOutOfRangeException(nameof(ano));
        if (valorObrigatorio < 0) throw new ArgumentOutOfRangeException(nameof(valorObrigatorio));

        ComunidadeId = comunidadeId;
        Mes = mes;
        Ano = ano;
        ValorObrigatorio = valorObrigatorio;
        ValorPago = 0;
        DataVencimento = dataVencimento;
        StatusPagamento = "PENDENTE";
    }

    public void DefinirNumeroFatura(string? numeroFatura)
    {
        NumeroFatura = string.IsNullOrWhiteSpace(numeroFatura)
            ? null
            : numeroFatura.Trim().ToUpperInvariant();
    }

    public void RegistrarPagamento(decimal valorPago, DateTime dataPagamento, string? numeroFatura, string? numeroRecibo)
    {
        if (valorPago < 0) throw new ArgumentOutOfRangeException(nameof(valorPago));
        ValorPago = valorPago;
        DataPagamento = dataPagamento;
        NumeroFatura = string.IsNullOrWhiteSpace(numeroFatura) ? null : numeroFatura.Trim().ToUpperInvariant();
        NumeroRecibo = string.IsNullOrWhiteSpace(numeroRecibo) ? null : numeroRecibo.Trim().ToUpperInvariant();
        StatusPagamento = ValorPago >= ValorObrigatorio ? "PAGO" : "PARCIAL";
    }
}
