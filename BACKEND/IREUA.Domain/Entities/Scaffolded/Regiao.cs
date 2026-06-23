using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Regiao
{
    public int Id { get; private set; }

    public string? Regiao1 { get; private set; }

    public bool? IsActive { get; private set; }

    private Regiao()
    {
    }

    public Regiao(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da regiao e obrigatorio.", nameof(nome));
        }

        Regiao1 = nome.Trim().ToUpperInvariant();
        IsActive = true;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da regiao e obrigatorio.", nameof(nome));
        }

        Regiao1 = nome.Trim().ToUpperInvariant();
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;
}
