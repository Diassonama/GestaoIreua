using IREUA.Domain.Entities.Scaffolded;

namespace IREUA.Application.Abstractions.Persistence;

public interface IConfiguracaoService
{
    Task<ConfiguracaoSistema> CadastrarConfiguracaoSistemaAsync(ConfiguracaoSistema entity, CancellationToken cancellationToken = default);
}