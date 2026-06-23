using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class TemplatesDocumento
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public string CabecalhoTemplate { get; private set; } = null!;

    public string ClausulaGarantiaTemplate { get; private set; } = null!;

    public string ClausulaEncerramentoTemplate { get; private set; } = null!;

    public DateTime DataAtualizacao { get; private set; }

    public virtual PrecosDocumento? PrecosDocumento { get; private set; }

    public virtual ICollection<SeriesDocumento> SeriesDocumentos { get; private set; } = new List<SeriesDocumento>();

    private TemplatesDocumento()
    {
    }

    public TemplatesDocumento(
        string nome,
        string cabecalhoTemplate,
        string clausulaGarantiaTemplate,
        string clausulaEncerramentoTemplate)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do template e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(cabecalhoTemplate))
        {
            throw new ArgumentException("O cabecalho do template e obrigatorio.", nameof(cabecalhoTemplate));
        }

        if (string.IsNullOrWhiteSpace(clausulaGarantiaTemplate))
        {
            throw new ArgumentException("A clausula de garantia do template e obrigatoria.", nameof(clausulaGarantiaTemplate));
        }

        if (string.IsNullOrWhiteSpace(clausulaEncerramentoTemplate))
        {
            throw new ArgumentException("A clausula de encerramento do template e obrigatoria.", nameof(clausulaEncerramentoTemplate));
        }

        Nome = nome.Trim().ToUpperInvariant();
        CabecalhoTemplate = cabecalhoTemplate.Trim();
        ClausulaGarantiaTemplate = clausulaGarantiaTemplate.Trim();
        ClausulaEncerramentoTemplate = clausulaEncerramentoTemplate.Trim();
        DataAtualizacao = DateTime.UtcNow;
    }

    public void AtualizarTemplate(
        string nome,
        string cabecalhoTemplate,
        string clausulaGarantiaTemplate,
        string clausulaEncerramentoTemplate)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do template e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(cabecalhoTemplate))
        {
            throw new ArgumentException("O cabecalho do template e obrigatorio.", nameof(cabecalhoTemplate));
        }

        if (string.IsNullOrWhiteSpace(clausulaGarantiaTemplate))
        {
            throw new ArgumentException("A clausula de garantia do template e obrigatoria.", nameof(clausulaGarantiaTemplate));
        }

        if (string.IsNullOrWhiteSpace(clausulaEncerramentoTemplate))
        {
            throw new ArgumentException("A clausula de encerramento do template e obrigatoria.", nameof(clausulaEncerramentoTemplate));
        }

        Nome = nome.Trim().ToUpperInvariant();
        CabecalhoTemplate = cabecalhoTemplate.Trim();
        ClausulaGarantiaTemplate = clausulaGarantiaTemplate.Trim();
        ClausulaEncerramentoTemplate = clausulaEncerramentoTemplate.Trim();
        DataAtualizacao = DateTime.UtcNow;
    }
}
