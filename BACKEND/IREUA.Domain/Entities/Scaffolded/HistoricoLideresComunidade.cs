using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class HistoricoLideresComunidade
{
    public int Id { get; private set; }

    public int ComunidadeId { get; private set; }

    public int PessoaId { get; private set; }

    public DateOnly DataInicio { get; private set; }

    public DateOnly? DataFim { get; private set; }

    public string? MotivoAlteracao { get; private set; }

    public string? Observacoes { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public virtual Comunidade Comunidade { get; private set; } = null!;

    public virtual Pessoa Pessoa { get; private set; } = null!;

    private HistoricoLideresComunidade()
    {
    }

    public HistoricoLideresComunidade(int comunidadeId, int pessoaId, DateOnly dataInicio, DateOnly? dataFim = null, string? motivoAlteracao = null, string? observacoes = null)
    {
        if (comunidadeId <= 0) throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        if (pessoaId <= 0) throw new ArgumentOutOfRangeException(nameof(pessoaId));
        if (dataFim.HasValue && dataFim.Value < dataInicio) throw new ArgumentException("A data fim nao pode ser inferior a data inicio.", nameof(dataFim));

        ComunidadeId = comunidadeId;
        PessoaId = pessoaId;
        DataInicio = dataInicio;
        DataFim = dataFim;
        MotivoAlteracao = string.IsNullOrWhiteSpace(motivoAlteracao) ? null : motivoAlteracao.Trim();
        Observacoes = string.IsNullOrWhiteSpace(observacoes) ? null : observacoes.Trim();
        DataCriacao = DateTime.UtcNow;
    }
}
