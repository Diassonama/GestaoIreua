using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class FormasPagamento
{
    public int Id { get; private set; }

    public string Codigo { get; private set; } = null!;

    public string Nome { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public virtual ICollection<TransacoesFinanceira> TransacoesFinanceiras { get; private set; } = new List<TransacoesFinanceira>();

    private FormasPagamento()
    {
    }

    public FormasPagamento(string codigo, string nome)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("O codigo da forma de pagamento e obrigatorio.", nameof(codigo));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da forma de pagamento e obrigatorio.", nameof(nome));
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Nome = nome.Trim().ToUpperInvariant();
        IsActive = true;
    }

    public void Alterar(string codigo, string nome)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("O codigo da forma de pagamento e obrigatorio.", nameof(codigo));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da forma de pagamento e obrigatorio.", nameof(nome));
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Nome = nome.Trim().ToUpperInvariant();
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;
}
