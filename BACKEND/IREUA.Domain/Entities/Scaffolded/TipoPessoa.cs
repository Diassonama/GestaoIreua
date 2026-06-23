using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class TipoPessoa
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public string? Descricao { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public virtual ICollection<Pessoa> Pessoas { get; private set; } = new List<Pessoa>();

    private TipoPessoa()
    {
    }

    public TipoPessoa(string nome, string? descricao = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de pessoa e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        IsActive = true;
        DataCriacao = DateTime.UtcNow;
    }

    public void Alterar(string nome, string? descricao)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do tipo de pessoa e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;
}
