using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class LogsAuditorium
{
    public long Id { get; private set; }

    public int UtilizadorId { get; private set; }

    public string Acao { get; private set; } = null!;

    public string TabelaAfetada { get; private set; } = null!;

    public string RegistroId { get; private set; } = null!;

    public string Descricao { get; private set; } = null!;

    public DateTime DataRegisto { get; private set; }

    public virtual User Utilizador { get; private set; } = null!;

    private LogsAuditorium()
    {
    }

    public LogsAuditorium(int utilizadorId, string acao, string tabelaAfetada, string registroId, string descricao)
    {
        if (utilizadorId <= 0) throw new ArgumentOutOfRangeException(nameof(utilizadorId));
        if (string.IsNullOrWhiteSpace(acao)) throw new ArgumentException("A acao de auditoria e obrigatoria.", nameof(acao));
        if (string.IsNullOrWhiteSpace(tabelaAfetada)) throw new ArgumentException("A tabela afetada e obrigatoria.", nameof(tabelaAfetada));
        if (string.IsNullOrWhiteSpace(registroId)) throw new ArgumentException("O registro afetado e obrigatorio.", nameof(registroId));
        if (string.IsNullOrWhiteSpace(descricao)) throw new ArgumentException("A descricao da auditoria e obrigatoria.", nameof(descricao));

        UtilizadorId = utilizadorId;
        Acao = acao.Trim().ToUpperInvariant();
        TabelaAfetada = tabelaAfetada.Trim().ToUpperInvariant();
        RegistroId = registroId.Trim();
        Descricao = descricao.Trim();
        DataRegisto = DateTime.UtcNow;
    }
}
