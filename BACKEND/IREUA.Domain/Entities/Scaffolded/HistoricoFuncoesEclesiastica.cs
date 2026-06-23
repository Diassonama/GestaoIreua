using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class HistoricoFuncoesEclesiastica
{
    public int Id { get; private set; }

    public int PessoaId { get; private set; }

    public int FuncaoId { get; private set; }

    public DateOnly DataNomeacao { get; private set; }

    public string LocalNomeacao { get; private set; } = null!;

    public string? Oficiante { get; private set; }

    public string? Observacoes { get; private set; }

    public DateTime DataRegisto { get; private set; }

    public virtual Funco Funcao { get; private set; } = null!;

    public virtual Pessoa Pessoa { get; private set; } = null!;

    private HistoricoFuncoesEclesiastica()
    {
    }

    public HistoricoFuncoesEclesiastica(int pessoaId, int funcaoId, DateOnly dataNomeacao, string localNomeacao, string? oficiante = null, string? observacoes = null)
    {
        if (pessoaId <= 0) throw new ArgumentOutOfRangeException(nameof(pessoaId));
        if (funcaoId <= 0) throw new ArgumentOutOfRangeException(nameof(funcaoId));
        if (string.IsNullOrWhiteSpace(localNomeacao)) throw new ArgumentException("O local de nomeacao e obrigatorio.", nameof(localNomeacao));

        PessoaId = pessoaId;
        FuncaoId = funcaoId;
        DataNomeacao = dataNomeacao;
        LocalNomeacao = localNomeacao.Trim();
        Oficiante = string.IsNullOrWhiteSpace(oficiante) ? null : oficiante.Trim();
        Observacoes = string.IsNullOrWhiteSpace(observacoes) ? null : observacoes.Trim();
        DataRegisto = DateTime.UtcNow;
    }
}
