using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class AnexosMinistro
{
    public int Id { get; private set; }

    public int PessoaId { get; private set; }

    public int TipoDocumentoId { get; private set; }

    public string? Instituicao { get; private set; }

    public string? NumeroDocumento { get; private set; }

    public int? AnoConclusao { get; private set; }

    public string ArquivoUrl { get; private set; } = null!;

    public DateTime DataUpload { get; private set; }

    public virtual Pessoa Pessoa { get; private set; } = null!;

    public virtual TiposDocumentosAnexo TipoDocumento { get; private set; } = null!;

    private AnexosMinistro()
    {
    }

    public AnexosMinistro(int pessoaId, int tipoDocumentoId, string arquivoUrl, string? instituicao = null, string? numeroDocumento = null, int? anoConclusao = null)
    {
        if (pessoaId <= 0) throw new ArgumentOutOfRangeException(nameof(pessoaId));
        if (tipoDocumentoId <= 0) throw new ArgumentOutOfRangeException(nameof(tipoDocumentoId));
        if (string.IsNullOrWhiteSpace(arquivoUrl)) throw new ArgumentException("O arquivo do anexo e obrigatorio.", nameof(arquivoUrl));
        if (anoConclusao is < 0) throw new ArgumentOutOfRangeException(nameof(anoConclusao));

        PessoaId = pessoaId;
        TipoDocumentoId = tipoDocumentoId;
        ArquivoUrl = arquivoUrl.Trim();
        Instituicao = string.IsNullOrWhiteSpace(instituicao) ? null : instituicao.Trim();
        NumeroDocumento = string.IsNullOrWhiteSpace(numeroDocumento) ? null : numeroDocumento.Trim().ToUpperInvariant();
        AnoConclusao = anoConclusao;
        DataUpload = DateTime.UtcNow;
    }
}
