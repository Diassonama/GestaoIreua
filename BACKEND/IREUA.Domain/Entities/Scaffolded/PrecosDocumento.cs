using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class PrecosDocumento
{
    public int TemplateId { get; private set; }

    public decimal ValorEmissao { get; private set; }

    public DateTime DataAtualizacao { get; private set; }

    public virtual TemplatesDocumento Template { get; private set; } = null!;

    private PrecosDocumento()
    {
    }

    public PrecosDocumento(int templateId, decimal valorEmissao)
    {
        if (templateId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(templateId));
        }

        if (valorEmissao < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(valorEmissao));
        }

        TemplateId = templateId;
        ValorEmissao = valorEmissao;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void AtualizarValor(decimal novoValor)
    {
        if (novoValor < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(novoValor));
        }

        ValorEmissao = novoValor;
        DataAtualizacao = DateTime.UtcNow;
    }
}
