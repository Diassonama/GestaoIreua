using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class ControloSequencialGlobal
{
    public string Chave { get; private set; } = null!;

    public int UltimoNumero { get; private set; }

    private ControloSequencialGlobal()
    {
    }

    public ControloSequencialGlobal(string chave, int ultimoNumero)
    {
        if (string.IsNullOrWhiteSpace(chave))
        {
            throw new ArgumentException("A chave do controlo sequencial e obrigatoria.", nameof(chave));
        }

        if (ultimoNumero < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ultimoNumero));
        }

        Chave = chave.Trim().ToUpperInvariant();
        UltimoNumero = ultimoNumero;
    }

    public void DefinirUltimoNumero(int ultimoNumero)
    {
        if (ultimoNumero < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ultimoNumero));
        }

        UltimoNumero = ultimoNumero;
    }

    public void Incrementar()
    {
        UltimoNumero++;
    }
}
