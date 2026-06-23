using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class AgendaEvento
{
    public int Id { get; private set; }

    public int? ComunidadeId { get; private set; }

    public string Titulo { get; private set; } = null!;

    public string Descricao { get; private set; } = null!;

    public DateTime DataInicio { get; private set; }

    public DateTime DataTermino { get; private set; }

    public string Localizacao { get; private set; } = null!;

    public string TipoEvento { get; private set; } = null!;

    public DateTime DataRegisto { get; private set; }

    public virtual Comunidade? Comunidade { get; private set; }

    private AgendaEvento()
    {
    }

    public AgendaEvento(string titulo, string descricao, DateTime dataInicio, DateTime dataTermino, string localizacao, string tipoEvento, int? comunidadeId = null)
    {
        if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("O titulo do evento e obrigatorio.", nameof(titulo));
        if (string.IsNullOrWhiteSpace(descricao)) throw new ArgumentException("A descricao do evento e obrigatoria.", nameof(descricao));
        if (string.IsNullOrWhiteSpace(localizacao)) throw new ArgumentException("A localizacao do evento e obrigatoria.", nameof(localizacao));
        if (string.IsNullOrWhiteSpace(tipoEvento)) throw new ArgumentException("O tipo do evento e obrigatorio.", nameof(tipoEvento));
        if (dataTermino < dataInicio) throw new ArgumentException("A data de termino nao pode ser inferior a data de inicio.", nameof(dataTermino));
        if (comunidadeId is <= 0) throw new ArgumentOutOfRangeException(nameof(comunidadeId));

        Titulo = titulo.Trim();
        Descricao = descricao.Trim();
        DataInicio = dataInicio;
        DataTermino = dataTermino;
        Localizacao = localizacao.Trim();
        TipoEvento = tipoEvento.Trim().ToUpperInvariant();
        ComunidadeId = comunidadeId;
        DataRegisto = DateTime.UtcNow;
    }
}
