using IREUA.Application.Common.DTOs;

namespace IREUA.Application.Abstractions.Services;

public interface IDocumentoService
{
    Task<DocumentoGeradoResultadoDto> EmitirDocumentoAsync(EmitirDocumentoDto dto, CancellationToken cancellationToken = default);

    Task<ValidacaoDocumentoResultadoDto?> ObterDadosValidacaoPublicaAsync(Guid codigoValidacao, CancellationToken cancellationToken = default);

    Task<DocumentoPdfResultadoDto?> GerarPdfDocumentoEmitidoAsync(int documentoId, CancellationToken cancellationToken = default);

    Task<DocumentoPdfResultadoDto?> GerarPdfDocumentoEmitidoPorCodigoAsync(Guid codigoValidacao, CancellationToken cancellationToken = default);

    Task<CredencialResultadoDto?> ObterCredencialAsync(int documentoId, CancellationToken cancellationToken = default);

    Task<CredencialResultadoDto?> ObterCredencialPorCodigoAsync(Guid codigoValidacao, CancellationToken cancellationToken = default);
}
