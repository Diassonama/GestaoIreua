using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Patrimonio
{
    public int Id { get; private set; }

    public int ComunidadeId { get; private set; }

    public int ModeloId { get; private set; }

    public string NumeroEtiqueta { get; private set; } = null!;

    public string? NumeroSerie { get; private set; }

    public string EstadoConservacao { get; private set; } = null!;

    public decimal? ValorAquisicao { get; private set; }

    public DateOnly? DataAquisicao { get; private set; }

    public string? Observacoes { get; private set; }

    public string? FotoUrl { get; private set; }

    public DateTime DataRegisto { get; private set; }

    public virtual Comunidade Comunidade { get; private set; } = null!;

    public virtual ModelosEquipamento Modelo { get; private set; } = null!;

    private Patrimonio()
    {
    }

    public Patrimonio(int comunidadeId, int modeloId, string numeroEtiqueta, string estadoConservacao, string? numeroSerie = null, decimal? valorAquisicao = null, DateOnly? dataAquisicao = null, string? observacoes = null, string? fotoUrl = null)
    {
        if (comunidadeId <= 0) throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        if (modeloId <= 0) throw new ArgumentOutOfRangeException(nameof(modeloId));
        if (string.IsNullOrWhiteSpace(numeroEtiqueta)) throw new ArgumentException("O numero de etiqueta e obrigatorio.", nameof(numeroEtiqueta));
        if (string.IsNullOrWhiteSpace(estadoConservacao)) throw new ArgumentException("O estado de conservacao e obrigatorio.", nameof(estadoConservacao));
        if (valorAquisicao is < 0) throw new ArgumentOutOfRangeException(nameof(valorAquisicao));

        ComunidadeId = comunidadeId;
        ModeloId = modeloId;
        NumeroEtiqueta = numeroEtiqueta.Trim().ToUpperInvariant();
        EstadoConservacao = estadoConservacao.Trim().ToUpperInvariant();
        NumeroSerie = string.IsNullOrWhiteSpace(numeroSerie) ? null : numeroSerie.Trim().ToUpperInvariant();
        ValorAquisicao = valorAquisicao;
        DataAquisicao = dataAquisicao;
        Observacoes = string.IsNullOrWhiteSpace(observacoes) ? null : observacoes.Trim();
        FotoUrl = string.IsNullOrWhiteSpace(fotoUrl) ? null : fotoUrl.Trim();
        DataRegisto = DateTime.UtcNow;
    }
}
