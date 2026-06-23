namespace IREUA.Application.Common.DTOs;

public sealed record EmitirDocumentoDto
{
    public int TemplateId { get; init; }

    public int PessoaId { get; init; }

    public int ComunidadeId { get; init; }

    public int? EstruturaIgrejaId { get; init; }

    public string Bairro { get; init; } = string.Empty;

    public string? Rua { get; init; }

    public int ValidadeMeses { get; init; } = 12;

    public int AssinantePrincipalId { get; init; }

    public int? AssinanteAuxiliarId { get; init; }
}
