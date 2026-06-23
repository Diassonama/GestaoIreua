using IREUA.Application.Auth.Handlers;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using IREUA.Domain.Entities.Scaffolded;

namespace IREUA.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            cfg.RegisterGenericHandlers = true;
        });

        services.AddScoped<RegisterUserHandler>();
        services.AddScoped<LoginUserHandler>();
        services.AddScoped<RefreshTokenHandler>();

        RegisterCrudHandlers(services);

        return services;
    }

    private static void RegisterCrudHandlers(IServiceCollection services)
    {
        var assembly = typeof(AgendaEvento).Assembly;
        var entityTypes = assembly
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Namespace == "IREUA.Domain.Entities.Scaffolded");

        foreach (var entityType in entityTypes)
        {
            var getAllServiceType = typeof(IRequestHandler<,>).MakeGenericType(
                typeof(Common.CRUD.GetAllQuery<>).MakeGenericType(entityType),
                typeof(IReadOnlyList<>).MakeGenericType(entityType));
            var getAllImplementationType = typeof(Common.CRUD.GetAllQueryHandler<>).MakeGenericType(entityType);
            services.AddTransient(getAllServiceType, getAllImplementationType);

            var getByIdServiceType = typeof(IRequestHandler<,>).MakeGenericType(
                typeof(Common.CRUD.GetByIdQuery<>).MakeGenericType(entityType),
                entityType);
            var getByIdImplementationType = typeof(Common.CRUD.GetByIdQueryHandler<>).MakeGenericType(entityType);
            services.AddTransient(getByIdServiceType, getByIdImplementationType);

            var createServiceType = typeof(IRequestHandler<,>).MakeGenericType(
                typeof(Common.CRUD.CreateCommand<>).MakeGenericType(entityType),
                entityType);
            var createImplementationType = typeof(Common.CRUD.CreateCommandHandler<>).MakeGenericType(entityType);
            services.AddTransient(createServiceType, createImplementationType);

            var updateServiceType = typeof(IRequestHandler<,>).MakeGenericType(
                typeof(Common.CRUD.UpdateCommand<>).MakeGenericType(entityType),
                typeof(bool));
            var updateImplementationType = typeof(Common.CRUD.UpdateCommandHandler<>).MakeGenericType(entityType);
            services.AddTransient(updateServiceType, updateImplementationType);

            var deleteServiceType = typeof(IRequestHandler<,>).MakeGenericType(
                typeof(Common.CRUD.DeleteCommand<>).MakeGenericType(entityType),
                typeof(bool));
            var deleteImplementationType = typeof(Common.CRUD.DeleteCommandHandler<>).MakeGenericType(entityType);
            services.AddTransient(deleteServiceType, deleteImplementationType);
        }
    }
}
