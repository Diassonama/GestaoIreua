using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class EstadosCivi
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public bool IsActivo { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public virtual ICollection<Pessoa> Pessoas { get; private set; } = new List<Pessoa>();

    private EstadosCivi()
    {
    }

    public EstadosCivi(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do estado civil e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
        IsActivo = true;
        DataCriacao = DateTime.UtcNow;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do estado civil e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
    }

    public void Ativar() => IsActivo = true;

    public void Desativar() => IsActivo = false;
}
