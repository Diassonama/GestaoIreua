using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class TiposTransacao
{
    public int Id { get; private set; }

    public string Codigo { get; private set; } = null!;

    public string Nome { get; private set; } = null!;

    public string Categoria { get; private set; } = null!;

    public bool IsActive { get; private set; }

    private TiposTransacao()
    {
    }

    public TiposTransacao(string codigo, string nome, string categoria)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("O codigo do tipo de transacao e obrigatorio.", nameof(codigo));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de transacao e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(categoria))
        {
            throw new ArgumentException("A categoria do tipo de transacao e obrigatoria.", nameof(categoria));
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Nome = nome.Trim().ToUpperInvariant();
        Categoria = categoria.Trim().ToUpperInvariant();
        IsActive = true;
    }

    public void Alterar(string codigo, string nome, string categoria)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("O codigo do tipo de transacao e obrigatorio.", nameof(codigo));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de transacao e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(categoria))
        {
            throw new ArgumentException("A categoria do tipo de transacao e obrigatoria.", nameof(categoria));
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Nome = nome.Trim().ToUpperInvariant();
        Categoria = categoria.Trim().ToUpperInvariant();
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;
}
