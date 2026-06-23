using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class HistoricoNotificaco
{
    public long Id { get; private set; }

    public int ComunidadeId { get; private set; }

    public string Meio { get; private set; } = null!;

    public string Destinatario { get; private set; } = null!;

    public string? Assunto { get; private set; }

    public string Mensagem { get; private set; } = null!;

    public string StatusEnvio { get; private set; } = null!;

    public DateTime DataEnvio { get; private set; }

    public virtual Comunidade Comunidade { get; private set; } = null!;

    private HistoricoNotificaco()
    {
    }

    public HistoricoNotificaco(int comunidadeId, string meio, string destinatario, string mensagem, string statusEnvio, string? assunto = null)
    {
        if (comunidadeId <= 0) throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        if (string.IsNullOrWhiteSpace(meio)) throw new ArgumentException("O meio de notificacao e obrigatorio.", nameof(meio));
        if (string.IsNullOrWhiteSpace(destinatario)) throw new ArgumentException("O destinatario da notificacao e obrigatorio.", nameof(destinatario));
        if (string.IsNullOrWhiteSpace(mensagem)) throw new ArgumentException("A mensagem da notificacao e obrigatoria.", nameof(mensagem));
        if (string.IsNullOrWhiteSpace(statusEnvio)) throw new ArgumentException("O status de envio e obrigatorio.", nameof(statusEnvio));

        ComunidadeId = comunidadeId;
        Meio = meio.Trim().ToUpperInvariant();
        Destinatario = destinatario.Trim();
        Mensagem = mensagem.Trim();
        StatusEnvio = statusEnvio.Trim().ToUpperInvariant();
        Assunto = string.IsNullOrWhiteSpace(assunto) ? null : assunto.Trim();
        DataEnvio = DateTime.UtcNow;
    }
}
