using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IsconApi.Application.Common.Interfaces;
using IsconApi.Infrastructure.Persistence;

namespace IsconApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<IsconDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsAssembly(typeof(IsconDbContext).Assembly.FullName);

                    // ── Transient failure fix: retry automatically on connection drops ──
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null
                    );

                    // ── Connection timeout ──
                    npgsqlOptions.CommandTimeout(60);
                }
            )
            // ── Reduce verbose EF Core logging in production ──
            .EnableDetailedErrors(false)
            .EnableSensitiveDataLogging(false)
        );

        services.AddScoped<IIsconDbContext>(provider => provider.GetRequiredService<IsconDbContext>());

        return services;
    }
}

