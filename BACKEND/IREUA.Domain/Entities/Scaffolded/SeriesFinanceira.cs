using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class SeriesFinanceira
{
    public int Id { get; private set; }

    public string TipoDocumento { get; private set; } = null!;

    public int Ano { get; private set; }

    public int UltimoNumero { get; private set; }

    private SeriesFinanceira()
    {
    }

    public SeriesFinanceira(string tipoDocumento, int ano, int ultimoNumero)
    {
        if (string.IsNullOrWhiteSpace(tipoDocumento))
        {
            throw new ArgumentException("O tipo de documento e obrigatorio.", nameof(tipoDocumento));
        }

        if (ano < 1900)
        {
            throw new ArgumentOutOfRangeException(nameof(ano));
        }

        if (ultimoNumero < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ultimoNumero));
        }

        TipoDocumento = tipoDocumento.Trim().ToUpperInvariant();
        Ano = ano;
        UltimoNumero = ultimoNumero;
    }

    public void Alterar(string tipoDocumento, int ano)
    {
        if (string.IsNullOrWhiteSpace(tipoDocumento))
        {
            throw new ArgumentException("O tipo de documento e obrigatorio.", nameof(tipoDocumento));
        }

        if (ano < 1900)
        {
            throw new ArgumentOutOfRangeException(nameof(ano));
        }

        TipoDocumento = tipoDocumento.Trim().ToUpperInvariant();
        Ano = ano;
    }

    public void AvancarNumero()
    {
        UltimoNumero++;
    }

    public void Reiniciar(int ultimoNumero = 0)
    {
        if (ultimoNumero < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ultimoNumero));
        }

        UltimoNumero = ultimoNumero;
    }
}
