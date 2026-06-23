using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class TiposContacto
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public virtual ICollection<Contacto> Contactos { get; private set; } = new List<Contacto>();

    private TiposContacto()
    {
    }

    public TiposContacto(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de contacto e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
        IsActive = true;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de contacto e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;
}
