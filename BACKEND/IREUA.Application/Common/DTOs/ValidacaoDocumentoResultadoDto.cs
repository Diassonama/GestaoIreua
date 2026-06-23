namespace IREUA.Application.Common.DTOs;

public sealed record ValidacaoDocumentoResultadoDto(
    string NumeroDocumento,
    string TipoDocumento,
    string Status,
    DateTime DataEmissao,
    DateTime DataValidade,
    string NomePastor,
    string BilheteIdentidade,
    string CargoEclesiastico,
    string ComunidadeMae,
    string CodigoComunidade,
    string CentroPastoral,
    string Provincia,
    string Municipio,
    string Bairro,
    string Rua,
    string AssinadoPor,
    string CargoAssinante
);
