using IREUA.Application.Abstractions.Persistence;
using IREUA.Application.Abstractions.Security;
using IREUA.Application.Abstractions.Services;
using IREUA.Domain.Repositories;
using IREUA.Infrastructure.Persistence.Legacy;
using IREUA.Infrastructure.Persistence;
using IREUA.Infrastructure.Persistence.UnitOfWork;
using IREUA.Infrastructure.Repositories;
using IREUA.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;

namespace IREUA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ILegacyUnitOfWork, LegacyUnitOfWork>();
        services.AddScoped(typeof(IEntityReadRepository<>), typeof(EntityReadRepository<>));
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ILegacyAuthService, LegacyAuthService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<LegacyAdminSeeder>();
        services.AddScoped<IComunidadeService, ComunidadeService>();
        services.AddScoped<IEstruturaIgrejaService, EstruturaIgrejaService>();
        services.AddScoped<IConfiguracaoService, ConfiguracaoService>();
        services.AddScoped<IDocumentoService, DocumentoService>();
        services.AddScoped<IFinanceiroService, FinanceiroService>();
        services.AddScoped<IFinanceiroConsultaService, FinanceiroConsultaService>();

        return services;
    }
}
