using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Pessoa
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public int TipoPessoaId { get; private set; }

    public int? FuncaoId { get; private set; }

    public int ComunidadeId { get; private set; }

    public int? EstruturaIgrejaId { get; private set; }

    public string? NumeroDocumento { get; private set; }

    public DateOnly? DataNascimento { get; private set; }

    public int GeneroId { get; private set; }

    public int EstadoCivilId { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public string? FotoUrl { get; private set; }

    public string? FormacaoAcademica { get; private set; }

    public string? FormacaoReligiosa { get; private set; }

    public int? FormacaoAcademicaId { get; private set; }

    public int? FormacaoReligiosaId { get; private set; }

    public virtual ICollection<AnexosMinistro> AnexosMinistros { get; private set; } = new List<AnexosMinistro>();

    public virtual Comunidade Comunidade { get; private set; } = null!;

    public virtual ICollection<DocumentosEmitido> DocumentosEmitidos { get; private set; } = new List<DocumentosEmitido>();

    public virtual EstadosCivi EstadoCivil { get; private set; } = null!;

    public virtual EstruturasIgreja? EstruturaIgreja { get; private set; }

    public virtual FormacaoAcademica? FormacaoAcademicaCadastro { get; private set; }

    public virtual FormacaoReligiosa? FormacaoReligiosaCadastro { get; private set; }

    public virtual Funco? Funcao { get; private set; }

    public virtual Genero Genero { get; private set; } = null!;

    public virtual ICollection<HistoricoFuncoesEclesiastica> HistoricoFuncoesEclesiasticas { get; private set; } = new List<HistoricoFuncoesEclesiastica>();

    public virtual ICollection<HistoricoLideresComunidade> HistoricoLideresComunidades { get; private set; } = new List<HistoricoLideresComunidade>();

    public virtual TipoPessoa TipoPessoa { get; private set; } = null!;

    private Pessoa()
    {
    }

    public Pessoa(
        string nome,
        int tipoPessoaId,
        int comunidadeId,
        string? numeroDocumento = null,
        int? funcaoId = null,
        int? estruturaIgrejaId = null,
        DateOnly? dataNascimento = null,
        int generoId = default,
        int estadoCivilId = default,
        string? fotoUrl = null,
        string? formacaoAcademica = null,
        string? formacaoReligiosa = null,
        int? formacaoAcademicaId = null,
        int? formacaoReligiosaId = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome e obrigatorio.", nameof(nome));
        }

        if (tipoPessoaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tipoPessoaId));
        }

        if (comunidadeId <= 0)
        {
            throw new ArgumentException("A pessoa deve obrigatoriamente pertencer a uma Comunidade.", nameof(comunidadeId));
        }

        if (generoId <= 0)
        {
            throw new ArgumentException("Genero e obrigatorio.", nameof(generoId));
        }

        if (estadoCivilId <= 0)
        {
            throw new ArgumentException("Estado civil e obrigatorio.", nameof(estadoCivilId));
        }

        Nome = nome.Trim().ToUpperInvariant();
        TipoPessoaId = tipoPessoaId;
        ComunidadeId = comunidadeId;
        NumeroDocumento = string.IsNullOrWhiteSpace(numeroDocumento) ? null : numeroDocumento.Trim().ToUpperInvariant();
        FuncaoId = funcaoId;
        EstruturaIgrejaId = estruturaIgrejaId;
        DataNascimento = dataNascimento;
        GeneroId = generoId;
        EstadoCivilId = estadoCivilId;
        FotoUrl = string.IsNullOrWhiteSpace(fotoUrl) ? null : fotoUrl.Trim();
        FormacaoAcademica = string.IsNullOrWhiteSpace(formacaoAcademica) ? null : formacaoAcademica.Trim();
        FormacaoReligiosa = string.IsNullOrWhiteSpace(formacaoReligiosa) ? null : formacaoReligiosa.Trim();
        FormacaoAcademicaId = formacaoAcademicaId;
        FormacaoReligiosaId = formacaoReligiosaId;
        IsActive = true;
        DataCriacao = DateTime.UtcNow;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
    }

    public void AlterarCadastro(
        string nome,
        int tipoPessoaId,
        int comunidadeId,
        int? funcaoId,
        int? estruturaIgrejaId,
        string? numeroDocumento,
        DateOnly? dataNascimento,
        int generoId,
        int estadoCivilId,
        int? formacaoAcademicaId,
        int? formacaoReligiosaId,
        string? formacaoAcademica = null,
        string? formacaoReligiosa = null)
    {
        AlterarNome(nome);

        if (tipoPessoaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tipoPessoaId));
        }

        if (comunidadeId <= 0)
        {
            throw new ArgumentException("A pessoa deve obrigatoriamente pertencer a uma Comunidade.", nameof(comunidadeId));
        }

        if (generoId <= 0)
        {
            throw new ArgumentException("Genero e obrigatorio.", nameof(generoId));
        }

        if (estadoCivilId <= 0)
        {
            throw new ArgumentException("Estado civil e obrigatorio.", nameof(estadoCivilId));
        }

        TipoPessoaId = tipoPessoaId;
        ComunidadeId = comunidadeId;
        FuncaoId = funcaoId;
        EstruturaIgrejaId = estruturaIgrejaId;
        DataNascimento = dataNascimento;
        GeneroId = generoId;
        EstadoCivilId = estadoCivilId;
        AlterarDocumento(numeroDocumento);
        AlterarFormacao(formacaoAcademica, formacaoReligiosa);
        AlterarFormacao(formacaoAcademicaId, formacaoReligiosaId);
    }

    public void AlterarDocumento(string? numeroDocumento)
    {
        NumeroDocumento = string.IsNullOrWhiteSpace(numeroDocumento)
            ? null
            : numeroDocumento.Trim().ToUpperInvariant();
    }

    public void AlterarFuncao(int? funcaoId)
    {
        FuncaoId = funcaoId;
    }

    public void AlterarEstruturaIgreja(int? estruturaIgrejaId)
    {
        EstruturaIgrejaId = estruturaIgrejaId;
    }

    public void AlterarFoto(string? fotoUrl)
    {
        FotoUrl = string.IsNullOrWhiteSpace(fotoUrl) ? null : fotoUrl.Trim();
    }

    public void AlterarFormacao(string? formacaoAcademica, string? formacaoReligiosa)
    {
        FormacaoAcademica = string.IsNullOrWhiteSpace(formacaoAcademica) ? null : formacaoAcademica.Trim();
        FormacaoReligiosa = string.IsNullOrWhiteSpace(formacaoReligiosa) ? null : formacaoReligiosa.Trim();
    }

    public void AlterarFormacao(int? formacaoAcademicaId, int? formacaoReligiosaId)
    {
        FormacaoAcademicaId = formacaoAcademicaId;
        FormacaoReligiosaId = formacaoReligiosaId;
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
