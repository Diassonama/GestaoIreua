using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Comunidade
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public string? CodigoComunidade { get; private set; }

    public string Bairro { get; private set; } = null!;

    public string? Rua { get; private set; }

    public int MunicipioId { get; private set; }

    public bool IsActivo { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public string? NomeLider { get; private set; }

    public int? NumeroEstimadoFieis { get; private set; }

    public int? NumeroHomens { get; private set; }

    public int? NumeroMulheres { get; private set; }

    public int? NumeroJovens { get; private set; }

    public int? NumeroCriancas { get; private set; }

    public string? ResponsavelProvincial { get; private set; }

    public string? ResponsavelMunicipal { get; private set; }

    public string? ResponsavelLocal { get; private set; }

    public virtual ICollection<AgendaEvento> AgendaEventos { get; private set; } = new List<AgendaEvento>();

    public virtual ICollection<Contacto> Contactos { get; private set; } = new List<Contacto>();

    public virtual ICollection<CotasMensaisComunidade> CotasMensaisComunidades { get; private set; } = new List<CotasMensaisComunidade>();

    public virtual ICollection<DocumentosEmitido> DocumentosEmitidos { get; private set; } = new List<DocumentosEmitido>();

    [JsonIgnore]
    public virtual ICollection<EstruturasIgreja> EstruturasIgrejas { get; private set; } = new List<EstruturasIgreja>();

    public virtual ICollection<HistoricoLideresComunidade> HistoricoLideresComunidades { get; private set; } = new List<HistoricoLideresComunidade>();

    public virtual ICollection<HistoricoNotificaco> HistoricoNotificacos { get; private set; } = new List<HistoricoNotificaco>();

    public virtual Municipio Municipio { get; private set; } = null!;

    public virtual ICollection<Patrimonio> Patrimonios { get; private set; } = new List<Patrimonio>();

    public virtual ICollection<Pessoa> Pessoas { get; private set; } = new List<Pessoa>();

    public virtual ICollection<TransacoesFinanceira> TransacoesFinanceiras { get; private set; } = new List<TransacoesFinanceira>();

    public virtual ICollection<User> Users { get; private set; } = new List<User>();

    public virtual ICollection<Visitante> Visitantes { get; private set; } = new List<Visitante>();

    private Comunidade()
    {
    }

    public Comunidade(
        string nome,
        string bairro,
        int municipioId,
        string? rua = null,
        string? nomeLider = null,
        int? numeroEstimadoFieis = null,
        int? numeroHomens = null,
        int? numeroMulheres = null,
        int? numeroJovens = null,
        int? numeroCriancas = null,
        string? responsavelProvincial = null,
        string? responsavelMunicipal = null,
        string? responsavelLocal = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da comunidade e obrigatorio.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(bairro))
        {
            throw new ArgumentException("O bairro da comunidade e obrigatorio.", nameof(bairro));
        }

        if (municipioId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(municipioId));
        }

        Nome = nome.Trim().ToUpperInvariant();
        Bairro = bairro.Trim();
        MunicipioId = municipioId;
        Rua = string.IsNullOrWhiteSpace(rua) ? null : rua.Trim();
        NomeLider = string.IsNullOrWhiteSpace(nomeLider) ? null : nomeLider.Trim();
        NumeroEstimadoFieis = numeroEstimadoFieis;
        NumeroHomens = numeroHomens;
        NumeroMulheres = numeroMulheres;
        NumeroJovens = numeroJovens;
        NumeroCriancas = numeroCriancas;
        ResponsavelProvincial = string.IsNullOrWhiteSpace(responsavelProvincial) ? null : responsavelProvincial.Trim();
        ResponsavelMunicipal = string.IsNullOrWhiteSpace(responsavelMunicipal) ? null : responsavelMunicipal.Trim();
        ResponsavelLocal = string.IsNullOrWhiteSpace(responsavelLocal) ? null : responsavelLocal.Trim();
        IsActivo = true;
        DataCriacao = DateTime.UtcNow;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da comunidade e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
    }

    public void AlterarEndereco(string bairro, int municipioId, string? rua)
    {
        if (string.IsNullOrWhiteSpace(bairro))
        {
            throw new ArgumentException("O bairro da comunidade e obrigatorio.", nameof(bairro));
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

    public void DefinirCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("O codigo da comunidade e obrigatorio.", nameof(codigo));
        }

        CodigoComunidade = codigo.Trim().ToUpperInvariant();
    }

    public void Desativar()
    {
        IsActivo = false;
    }

    public void Ativar()
    {
        IsActivo = true;
    }
}
