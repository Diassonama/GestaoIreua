using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;

namespace IREUA.Application.Abstractions.Persistence;

public interface IComunidadeService
{
    Task<Comunidade> CriarComunidadeAsync(CriarComunidadeDto dto, CancellationToken cancellationToken = default);
    Task<Comunidade?> AtualizarComunidadeAsync(int id, CriarComunidadeDto dto, CancellationToken cancellationToken = default);
}
