using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Visitante
{
    public int Id { get; private set; }

    public int ComunidadeId { get; private set; }

    public string NomeCompleto { get; private set; } = null!;

    public string? Telefone { get; private set; }

    public string? Email { get; private set; }

    public string? Endereco { get; private set; }

    public DateOnly DataVisita { get; private set; }

    public string? ConvidadoPor { get; private set; }

    public string? PedidoOracao { get; private set; }

    public string EstadoIntegracao { get; private set; } = null!;

    public DateTime DataRegisto { get; private set; }

    public virtual Comunidade Comunidade { get; private set; } = null!;

    private Visitante()
    {
    }

    public Visitante(
        int comunidadeId,
        string nomeCompleto,
        DateOnly dataVisita,
        string estadoIntegracao,
        string? telefone = null,
        string? email = null,
        string? endereco = null,
        string? convidadoPor = null,
        string? pedidoOracao = null)
    {
        if (comunidadeId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        }

        if (string.IsNullOrWhiteSpace(nomeCompleto))
        {
            throw new ArgumentException("O nome completo do visitante e obrigatorio.", nameof(nomeCompleto));
        }

        if (string.IsNullOrWhiteSpace(estadoIntegracao))
        {
            throw new ArgumentException("O estado de integracao do visitante e obrigatorio.", nameof(estadoIntegracao));
        }

        ComunidadeId = comunidadeId;
        NomeCompleto = nomeCompleto.Trim().ToUpperInvariant();
        DataVisita = dataVisita;
        EstadoIntegracao = estadoIntegracao.Trim().ToUpperInvariant();
        Telefone = string.IsNullOrWhiteSpace(telefone) ? null : telefone.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        Endereco = string.IsNullOrWhiteSpace(endereco) ? null : endereco.Trim();
        ConvidadoPor = string.IsNullOrWhiteSpace(convidadoPor) ? null : convidadoPor.Trim();
        PedidoOracao = string.IsNullOrWhiteSpace(pedidoOracao) ? null : pedidoOracao.Trim();
        DataRegisto = DateTime.UtcNow;
    }

    public void AlterarEstadoIntegracao(string estadoIntegracao)
    {
        if (string.IsNullOrWhiteSpace(estadoIntegracao))
        {
            throw new ArgumentException("O estado de integracao do visitante e obrigatorio.", nameof(estadoIntegracao));
        }

        EstadoIntegracao = estadoIntegracao.Trim().ToUpperInvariant();
    }
}
