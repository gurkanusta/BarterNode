using BarterNode.Application.Interfaces;
using BarterNode.Infrastructure.Data;
using BarterNode.Infrastructure.Persistence;
using BarterNode.Infrastructure.Services;
using BarterNode.Infrastructure.Services.External;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BarterNode.Infrastructure;

/// <summary>
/// Infrastructure katmanı servislerinin DI container'a kaydını sağlar.
/// API katmanından Program.cs içinde çağrılacaktır.
/// Development ortamında SQLite, Production ortamında PostgreSQL kullanılır.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        // ── EF Core: Ortama göre veritabanı sağlayıcısı seç ──
        services.AddDbContext<BarterNodeDbContext>(options =>
        {
            if (environment.IsDevelopment())
            {
                // Development: SQLite (kurulum gerektirmez)
                options.UseSqlite(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqliteOptions =>
                    {
                        sqliteOptions.MigrationsAssembly(typeof(BarterNodeDbContext).Assembly.FullName);
                    });
            }
            else
            {
                // Production: PostgreSQL
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                    npgsqlOptions =>
                    {
                        npgsqlOptions.MigrationsAssembly(typeof(BarterNodeDbContext).Assembly.FullName);
                        npgsqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 3,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorCodesToAdd: null);
                    });
            }
        });

        // ── Unit of Work & Repositories ──
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // ── Smart Valuator: HTTP clients + cache ──
        services.AddMemoryCache();

        services.AddHttpClient<TcmbApiClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.Add("Accept", "application/xml");
        });

        services.AddHttpClient<MetalsApiClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });

        services.AddScoped<IValuationService, ValuationService>();

        // ── SignalR ──
        services.AddSignalR();

        return services;
    }
}
