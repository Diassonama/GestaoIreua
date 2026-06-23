using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class AssinantesDocumento
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public string Cargo { get; private set; } = null!;

    public string? TituloEclesiastico { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime DataCadastro { get; private set; }

    public virtual ICollection<DocumentosEmitido> DocumentosEmitidoAssinanteAuxiliars { get; private set; } = new List<DocumentosEmitido>();

    public virtual ICollection<DocumentosEmitido> DocumentosEmitidoAssinantePrincipals { get; private set; } = new List<DocumentosEmitido>();

    private AssinantesDocumento()
    {
    }

    public AssinantesDocumento(string nome, string cargo, string? tituloEclesiastico = null)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("O nome do assinante e obrigatorio.", nameof(nome));
        if (string.IsNullOrWhiteSpace(cargo)) throw new ArgumentException("O cargo do assinante e obrigatorio.", nameof(cargo));

        Nome = nome.Trim().ToUpperInvariant();
        Cargo = cargo.Trim().ToUpperInvariant();
        TituloEclesiastico = string.IsNullOrWhiteSpace(tituloEclesiastico) ? null : tituloEclesiastico.Trim();
        IsActive = true;
        DataCadastro = DateTime.UtcNow;
    }

    public void Ativar() => IsActive = true;
    public void Desativar() => IsActive = false;
}
