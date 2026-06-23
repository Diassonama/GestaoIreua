using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Funco
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public int NivelHierarquico { get; private set; }

    public virtual ICollection<HistoricoFuncoesEclesiastica> HistoricoFuncoesEclesiasticas { get; private set; } = new List<HistoricoFuncoesEclesiastica>();

    public virtual ICollection<Pessoa> Pessoas { get; private set; } = new List<Pessoa>();

    private Funco()
    {
    }

    public Funco(string nome, int nivelHierarquico)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da funcao e obrigatorio.", nameof(nome));
        }

        if (nivelHierarquico < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(nivelHierarquico));
        }

        Nome = nome.Trim().ToUpperInvariant();
        NivelHierarquico = nivelHierarquico;
        IsActive = true;
        DataCriacao = DateTime.UtcNow;
    }

    public void Alterar(string nome, int nivelHierarquico)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da funcao e obrigatorio.", nameof(nome));
        }

        if (nivelHierarquico < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(nivelHierarquico));
        }

        Nome = nome.Trim().ToUpperInvariant();
        NivelHierarquico = nivelHierarquico;
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;
}
