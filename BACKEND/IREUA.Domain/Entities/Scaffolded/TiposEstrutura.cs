using System;
using System.Collections.Generic;

using System.Text.Json.Serialization;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class TiposEstrutura
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public string Prefixo { get; private set; } = null!;

    [JsonIgnore]
    public virtual ICollection<EstruturasIgreja> EstruturasIgrejas { get; private set; } = new List<EstruturasIgreja>();

    private TiposEstrutura()
    {
    }

    public TiposEstrutura(string nome, string prefixo)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de estrutura e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(prefixo))
        {
            throw new ArgumentException("O prefixo do tipo de estrutura e obrigatorio.", nameof(prefixo));
        }

        Nome = nome.Trim().ToUpperInvariant();
        Prefixo = prefixo.Trim().ToUpperInvariant();
    }

    public void Alterar(string nome, string prefixo)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de estrutura e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(prefixo))
        {
            throw new ArgumentException("O prefixo do tipo de estrutura e obrigatorio.", nameof(prefixo));
        }

        Nome = nome.Trim().ToUpperInvariant();
        Prefixo = prefixo.Trim().ToUpperInvariant();
    }
}
