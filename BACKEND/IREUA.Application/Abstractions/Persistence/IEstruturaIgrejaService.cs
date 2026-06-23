using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;

namespace IREUA.Application.Abstractions.Persistence;

public interface IEstruturaIgrejaService
{
    Task<EstruturasIgreja> CriarEstruturaIgrejaAsync(CriarEstruturaIgrejaDto dto, CancellationToken cancellationToken = default);
    Task<EstruturasIgreja?> AtualizarEstruturaIgrejaAsync(int id, CriarEstruturaIgrejaDto dto, CancellationToken cancellationToken = default);
}
