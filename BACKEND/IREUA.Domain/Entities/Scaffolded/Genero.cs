using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Genero
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public string Sigla { get; private set; } = null!;

    public bool IsActivo { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public virtual ICollection<Pessoa> Pessoas { get; private set; } = new List<Pessoa>();

    private Genero()
    {
    }

    public Genero(string nome, string sigla)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do genero e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(sigla))
        {
            throw new ArgumentException("A sigla do genero e obrigatoria.", nameof(sigla));
        }

        Nome = nome.Trim().ToUpperInvariant();
        Sigla = sigla.Trim().ToUpperInvariant();
        IsActivo = true;
        DataCriacao = DateTime.UtcNow;
    }

    public void Alterar(string nome, string sigla)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do genero e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(sigla))
        {
            throw new ArgumentException("A sigla do genero e obrigatoria.", nameof(sigla));
        }

        Nome = nome.Trim().ToUpperInvariant();
        Sigla = sigla.Trim().ToUpperInvariant();
    }

    public void Ativar() => IsActivo = true;

    public void Desativar() => IsActivo = false;
}
