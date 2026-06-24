namespace IREUA.Application.Common.DTOs;

public sealed record DocumentoEmitidoListaDto(
    int Id,
    string NumeroDocumento,
    string TipoDocumento,
    string PessoaNome,
    string ComunidadeNome,
    string? EstruturaNome,
    DateTime DataEmissao,
    DateTime DataFim,
    Guid CodigoValidacao,
    bool Pago
);
