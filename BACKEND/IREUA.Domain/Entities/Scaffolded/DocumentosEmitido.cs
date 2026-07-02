using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class DocumentosEmitido
{
    public int Id { get; private set; }

    public int SerieId { get; private set; }

    public string NumeroDocumento { get; private set; } = null!;

    public int PessoaId { get; private set; }

    public int ComunidadeId { get; private set; }

    public int? EstruturaIgrejaId { get; private set; }

    public string CabecalhoAplicado { get; private set; } = null!;

    public string ClausulaGarantiaAplicada { get; private set; } = null!;

    public string ClausulaEncerramentoAplicada { get; private set; } = null!;

    public string Bairro { get; private set; } = null!;

    public string? Rua { get; private set; }

    public int ValidadeMeses { get; private set; }

    public DateTime DataEmissao { get; private set; }

    public int AssinantePrincipalId { get; private set; }

    public int? AssinanteAuxiliarId { get; private set; }

    public DateTime DataInicio { get; private set; }

    public DateTime DataFim { get; private set; }

    public Guid CodigoValidacao { get; private set; }

    public virtual AssinantesDocumento? AssinanteAuxiliar { get; private set; }

    public virtual AssinantesDocumento AssinantePrincipal { get; private set; } = null!;

    public virtual Comunidade Comunidade { get; private set; } = null!;

    public virtual EstruturasIgreja? EstruturaIgreja { get; private set; }

    public virtual Pessoa Pessoa { get; private set; } = null!;

    public virtual SeriesDocumento Serie { get; private set; } = null!;

    public virtual ICollection<TransacoesFinanceira> TransacoesFinanceiras { get; private set; } = new List<TransacoesFinanceira>();

    private DocumentosEmitido()
    {
    }

    public DocumentosEmitido(
        int serieId,
        string numeroDocumento,
        int pessoaId,
        int comunidadeId,
        int? estruturaIgrejaId,
        string cabecalhoAplicado,
        string clausulaGarantiaAplicada,
        string clausulaEncerramentoAplicada,
        string bairro,
        string? rua,
        int validadeMeses,
        DateTime dataEmissao,
        int assinantePrincipalId,
        int? assinanteAuxiliarId,
        DateTime dataInicio,
        DateTime dataFim,
        Guid codigoValidacao)
    {
        if (serieId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(serieId));
        }

        if (string.IsNullOrWhiteSpace(numeroDocumento))
        {
            throw new ArgumentException("O numero do documento e obrigatorio.", nameof(numeroDocumento));
        }

        if (pessoaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pessoaId));
        }

        if (comunidadeId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        }

        if (string.IsNullOrWhiteSpace(cabecalhoAplicado))
        {
            throw new ArgumentException("O cabecalho aplicado e obrigatorio.", nameof(cabecalhoAplicado));
        }

        if (string.IsNullOrWhiteSpace(clausulaGarantiaAplicada))
        {
            throw new ArgumentException("A clausula de garantia aplicada e obrigatoria.", nameof(clausulaGarantiaAplicada));
        }

        if (string.IsNullOrWhiteSpace(clausulaEncerramentoAplicada))
        {
            throw new ArgumentException("A clausula de encerramento aplicada e obrigatoria.", nameof(clausulaEncerramentoAplicada));
        }

        if (string.IsNullOrWhiteSpace(bairro))
        {
            throw new ArgumentException("O bairro e obrigatorio.", nameof(bairro));
        }

        if (validadeMeses <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(validadeMeses));
        }

        if (assinantePrincipalId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(assinantePrincipalId));
        }

        SerieId = serieId;
        NumeroDocumento = numeroDocumento.Trim().ToUpperInvariant();
        PessoaId = pessoaId;
        ComunidadeId = comunidadeId;
        EstruturaIgrejaId = estruturaIgrejaId;
        CabecalhoAplicado = cabecalhoAplicado.Trim();
        ClausulaGarantiaAplicada = clausulaGarantiaAplicada.Trim();
        ClausulaEncerramentoAplicada = clausulaEncerramentoAplicada.Trim();
        Bairro = bairro.Trim();
        Rua = string.IsNullOrWhiteSpace(rua) ? null : rua.Trim();
        ValidadeMeses = validadeMeses;
        DataEmissao = dataEmissao;
        AssinantePrincipalId = assinantePrincipalId;
        AssinanteAuxiliarId = assinanteAuxiliarId;
        DataInicio = dataInicio;
        DataFim = dataFim;
        CodigoValidacao = codigoValidacao;
    }

    public void Reemitir(Guid codigoValidacao, DateTime dataEmissao, DateTime dataInicio, DateTime dataFim)
    {
        CodigoValidacao = codigoValidacao;
        DataEmissao = dataEmissao;
        DataInicio = dataInicio;
        DataFim = dataFim;
    }

    public void AtualizarPendente(
        int pessoaId,
        int comunidadeId,
        int? estruturaIgrejaId,
        string cabecalhoAplicado,
        string clausulaGarantiaAplicada,
        string clausulaEncerramentoAplicada,
        string bairro,
        string? rua,
        int validadeMeses,
        int assinantePrincipalId,
        int? assinanteAuxiliarId,
        DateTime dataFim)
    {
        if (pessoaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pessoaId));
        }

        if (comunidadeId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        }

        if (string.IsNullOrWhiteSpace(cabecalhoAplicado))
        {
            throw new ArgumentException("O cabecalho aplicado e obrigatorio.", nameof(cabecalhoAplicado));
        }

        if (string.IsNullOrWhiteSpace(clausulaGarantiaAplicada))
        {
            throw new ArgumentException("A clausula de garantia aplicada e obrigatoria.", nameof(clausulaGarantiaAplicada));
        }

        if (string.IsNullOrWhiteSpace(clausulaEncerramentoAplicada))
        {
            throw new ArgumentException("A clausula de encerramento aplicada e obrigatoria.", nameof(clausulaEncerramentoAplicada));
        }

        if (string.IsNullOrWhiteSpace(bairro))
        {
            throw new ArgumentException("O bairro e obrigatorio.", nameof(bairro));
        }

        if (validadeMeses <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(validadeMeses));
        }

        if (assinantePrincipalId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(assinantePrincipalId));
        }

        PessoaId = pessoaId;
        ComunidadeId = comunidadeId;
        EstruturaIgrejaId = estruturaIgrejaId;
        CabecalhoAplicado = cabecalhoAplicado.Trim();
        ClausulaGarantiaAplicada = clausulaGarantiaAplicada.Trim();
        ClausulaEncerramentoAplicada = clausulaEncerramentoAplicada.Trim();
        Bairro = bairro.Trim();
        Rua = string.IsNullOrWhiteSpace(rua) ? null : rua.Trim();
        ValidadeMeses = validadeMeses;
        AssinantePrincipalId = assinantePrincipalId;
        AssinanteAuxiliarId = assinanteAuxiliarId;
        DataFim = dataFim;
    }
}
