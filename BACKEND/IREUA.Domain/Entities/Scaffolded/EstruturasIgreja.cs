using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class EstruturasIgreja
{
    public int Id { get; private set; }

    public int ComunidadeId { get; private set; }

    public int TipoEstruturaId { get; private set; }

    public string Nome { get; private set; } = null!;

    public string? Credencial { get; private set; }

    public string Bairro { get; private set; } = null!;

    public string? Rua { get; private set; }

    public int MunicipioId { get; private set; }

    public string? NomeLider { get; private set; }

    public int? NumeroEstimadoFieis { get; private set; }

    public int? NumeroHomens { get; private set; }

    public int? NumeroMulheres { get; private set; }

    public int? NumeroJovens { get; private set; }

    public int? NumeroCriancas { get; private set; }

    public string? ResponsavelProvincial { get; private set; }

    public string? ResponsavelMunicipal { get; private set; }

    public string? ResponsavelLocal { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public virtual Comunidade Comunidade { get; private set; } = null!;

    public virtual ICollection<Contacto> Contactos { get; private set; } = new List<Contacto>();

    public virtual ICollection<DocumentosEmitido> DocumentosEmitidos { get; private set; } = new List<DocumentosEmitido>();

    public virtual Municipio Municipio { get; private set; } = null!;

    public virtual TiposEstrutura TipoEstrutura { get; private set; } = null!;

    public virtual ICollection<User> Users { get; private set; } = new List<User>();

    private EstruturasIgreja()
    {
    }

    public EstruturasIgreja(
        int comunidadeId,
        int tipoEstruturaId,
        string nome,
        string bairro,
        int municipioId,
        string? rua = null,
        string? nomeLider = null,
        string? credencial = null,
        int? numeroEstimadoFieis = null,
        int? numeroHomens = null,
        int? numeroMulheres = null,
        int? numeroJovens = null,
        int? numeroCriancas = null,
        string? responsavelProvincial = null,
        string? responsavelMunicipal = null,
        string? responsavelLocal = null)
    {
        if (comunidadeId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        }

        if (tipoEstruturaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tipoEstruturaId));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da estrutura e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(bairro))
        {
            throw new ArgumentException("O bairro da estrutura e obrigatorio.", nameof(bairro));
        }

        if (municipioId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(municipioId));
        }

        ComunidadeId = comunidadeId;
        TipoEstruturaId = tipoEstruturaId;
        Nome = nome.Trim().ToUpperInvariant();
        Bairro = bairro.Trim();
        MunicipioId = municipioId;
        Rua = string.IsNullOrWhiteSpace(rua) ? null : rua.Trim();
        NomeLider = string.IsNullOrWhiteSpace(nomeLider) ? null : nomeLider.Trim();
        Credencial = string.IsNullOrWhiteSpace(credencial) ? null : credencial.Trim();
        NumeroEstimadoFieis = numeroEstimadoFieis;
        NumeroHomens = numeroHomens;
        NumeroMulheres = numeroMulheres;
        NumeroJovens = numeroJovens;
        NumeroCriancas = numeroCriancas;
        ResponsavelProvincial = string.IsNullOrWhiteSpace(responsavelProvincial) ? null : responsavelProvincial.Trim();
        ResponsavelMunicipal = string.IsNullOrWhiteSpace(responsavelMunicipal) ? null : responsavelMunicipal.Trim();
        ResponsavelLocal = string.IsNullOrWhiteSpace(responsavelLocal) ? null : responsavelLocal.Trim();
        IsActive = true;
        DataCriacao = DateTime.UtcNow;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da estrutura e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
    }

    public void AlterarVinculos(int comunidadeId, int tipoEstruturaId)
    {
        if (comunidadeId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        }

        if (tipoEstruturaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tipoEstruturaId));
        }

        ComunidadeId = comunidadeId;
        TipoEstruturaId = tipoEstruturaId;
    }

    public void AlterarEndereco(string bairro, int municipioId, string? rua)
    {
        if (string.IsNullOrWhiteSpace(bairro))
        {
            throw new ArgumentException("O bairro da estrutura e obrigatorio.", nameof(bairro));
        }

        if (municipioId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(municipioId));
        }

        Bairro = bairro.Trim();
        MunicipioId = municipioId;
        Rua = string.IsNullOrWhiteSpace(rua) ? null : rua.Trim();
    }

    public void AlterarNomeLider(string? nomeLider)
    {
        NomeLider = string.IsNullOrWhiteSpace(nomeLider) ? null : nomeLider.Trim();
    }

    public void AlterarDadosRelatorio(
        int? numeroEstimadoFieis,
        int? numeroHomens,
        int? numeroMulheres,
        int? numeroJovens,
        int? numeroCriancas,
        string? responsavelProvincial,
        string? responsavelMunicipal,
        string? responsavelLocal)
    {
        NumeroEstimadoFieis = numeroEstimadoFieis;
        NumeroHomens = numeroHomens;
        NumeroMulheres = numeroMulheres;
        NumeroJovens = numeroJovens;
        NumeroCriancas = numeroCriancas;
        ResponsavelProvincial = string.IsNullOrWhiteSpace(responsavelProvincial) ? null : responsavelProvincial.Trim();
        ResponsavelMunicipal = string.IsNullOrWhiteSpace(responsavelMunicipal) ? null : responsavelMunicipal.Trim();
        ResponsavelLocal = string.IsNullOrWhiteSpace(responsavelLocal) ? null : responsavelLocal.Trim();
    }

    public void Desativar()
    {
        IsActive = false;
    }

    public void Ativar()
    {
        IsActive = true;
    }
}
