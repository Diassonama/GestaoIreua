using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class TiposDocumentosAnexo
{
    public int Id { get; private set; }

    public string Codigo { get; private set; } = null!;

    public string Nome { get; private set; } = null!;

    public bool IsObrigatorio { get; private set; }

    public bool IsActive { get; private set; }

    public virtual ICollection<AnexosMinistro> AnexosMinistros { get; private set; } = new List<AnexosMinistro>();

    private TiposDocumentosAnexo()
    {
    }

    public TiposDocumentosAnexo(string codigo, string nome, bool isObrigatorio)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("O codigo do tipo de documento anexo e obrigatorio.", nameof(codigo));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de documento anexo e obrigatorio.", nameof(nome));
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Nome = nome.Trim().ToUpperInvariant();
        IsObrigatorio = isObrigatorio;
        IsActive = true;
    }

    public void Alterar(string codigo, string nome, bool isObrigatorio)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("O codigo do tipo de documento anexo e obrigatorio.", nameof(codigo));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de documento anexo e obrigatorio.", nameof(nome));
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Nome = nome.Trim().ToUpperInvariant();
        IsObrigatorio = isObrigatorio;
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;
}
