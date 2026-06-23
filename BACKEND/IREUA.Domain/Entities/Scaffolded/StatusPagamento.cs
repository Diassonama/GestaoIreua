using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class StatusPagamento
{
    public int Id { get; private set; }

    public string Codigo { get; private set; } = null!;

    public string Nome { get; private set; } = null!;

    public string? Descricao { get; private set; }

    public string? CorHexadecimal { get; private set; }

    private StatusPagamento()
    {
    }

    public StatusPagamento(string codigo, string nome, string? descricao = null, string? corHexadecimal = null)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("O codigo do status de pagamento e obrigatorio.", nameof(codigo));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do status de pagamento e obrigatorio.", nameof(nome));
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Nome = nome.Trim().ToUpperInvariant();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        CorHexadecimal = string.IsNullOrWhiteSpace(corHexadecimal) ? null : corHexadecimal.Trim().ToUpperInvariant();
    }

    public void Alterar(string codigo, string nome, string? descricao, string? corHexadecimal)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("O codigo do status de pagamento e obrigatorio.", nameof(codigo));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do status de pagamento e obrigatorio.", nameof(nome));
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Nome = nome.Trim().ToUpperInvariant();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        CorHexadecimal = string.IsNullOrWhiteSpace(corHexadecimal) ? null : corHexadecimal.Trim().ToUpperInvariant();
    }
}
