using LiveryGenerator.Application.Abstractions;
using LiveryGenerator.Infrastructure.InMemory;
using LiveryGenerator.Infrastructure.Messaging;
using LiveryGenerator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LiveryGenerator.Infrastructure;

/// <summary>
/// Единственное место, где интерфейсы из Application связываются с конкретными реализациями.
/// Режим выбирается настройкой Infrastructure:Mode: Postgres (PostgreSQL + RabbitMQ) или InMemory.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var mode = configuration["Infrastructure:Mode"] ?? "InMemory";

        if (mode.Equals("Postgres", StringComparison.OrdinalIgnoreCase))
            AddPostgresAndRabbitMq(services, configuration);
        else
            AddInMemory(services);

        return services;
    }

    private static void AddPostgresAndRabbitMq(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Postgres")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IProjectRepository, EfProjectRepository>();
        services.AddScoped<IRatingRepository, EfRatingRepository>();
        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddScoped<ICatalogRanking, EfCatalogRanking>();

        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.Section));
        services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();
    }

    private static void AddInMemory(IServiceCollection services)
    {
        services.AddSingleton<InMemoryStore>();

        services.AddScoped<InMemoryUnitOfWork>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<InMemoryUnitOfWork>());
        services.AddScoped<IProjectRepository, InMemoryProjectRepository>();
        services.AddScoped<IRatingRepository, InMemoryRatingRepository>();
        services.AddScoped<IUserRepository, InMemoryUserRepository>();
        services.AddScoped<ICatalogRanking, InMemoryCatalogRanking>();

        services.AddSingleton<IEventPublisher, InMemoryEventPublisher>();
    }
}
