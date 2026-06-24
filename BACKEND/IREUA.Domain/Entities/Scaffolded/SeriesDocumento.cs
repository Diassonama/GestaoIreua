using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class SeriesDocumento
{
    public int Id { get; private set; }

    public int TemplateId { get; private set; }

    public string SiglaDoc { get; private set; } = null!;

    public string Serie { get; private set; } = null!;

    public int Ano { get; private set; }

    public int Numerador { get; private set; }

    public DateTime? DataUltimoDoc { get; private set; }

    public bool Ativa { get; private set; }

    public virtual ICollection<DocumentosEmitido> DocumentosEmitidos { get; private set; } = new List<DocumentosEmitido>();

    public virtual TemplatesDocumento Template { get; private set; } = null!;

    private SeriesDocumento()
    {
    }

    public SeriesDocumento(int templateId, string siglaDoc, string serie, int ano, int numerador)
    {
        if (templateId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(templateId));
        }

        if (string.IsNullOrWhiteSpace(siglaDoc))
        {
            throw new ArgumentException("A sigla do documento e obrigatoria.", nameof(siglaDoc));
        }

        if (string.IsNullOrWhiteSpace(serie))
        {
            throw new ArgumentException("A serie do documento e obrigatoria.", nameof(serie));
        }

        if (ano < 1900)
        {
            throw new ArgumentOutOfRangeException(nameof(ano));
        }

        if (numerador < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(numerador));
        }

        TemplateId = templateId;
        SiglaDoc = siglaDoc.Trim().ToUpperInvariant();
        Serie = serie.Trim().ToUpperInvariant();
        Ano = ano;
        Numerador = numerador;
        Ativa = true;
    }

    public void Alterar(string siglaDoc, string serie, int ano)
    {
        if (string.IsNullOrWhiteSpace(siglaDoc))
        {
            throw new ArgumentException("A sigla do documento e obrigatoria.", nameof(siglaDoc));
        }

        if (string.IsNullOrWhiteSpace(serie))
        {
            throw new ArgumentException("A serie do documento e obrigatoria.", nameof(serie));
        }

        if (ano < 1900)
        {
            throw new ArgumentOutOfRangeException(nameof(ano));
        }

        SiglaDoc = siglaDoc.Trim().ToUpperInvariant();
        Serie = serie.Trim().ToUpperInvariant();
        Ano = ano;
    }

    public void RegistrarDocumentoEmitido()
    {
        Numerador++;
        DataUltimoDoc = DateTime.UtcNow;
    }

    public void Reiniciar(int numerador = 0)
    {
        if (numerador < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(numerador));
        }

        Numerador = numerador;
        DataUltimoDoc = null;
    }

    public void Ativar() => Ativa = true;

    public void Desativar() => Ativa = false;
}
