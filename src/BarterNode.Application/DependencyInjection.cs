using Microsoft.Extensions.DependencyInjection;

namespace BarterNode.Application;

/// <summary>
/// Application katmanı servislerinin DI container'a kaydını sağlar.
/// API katmanından Program.cs içinde çağrılacaktır.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // MediatR handler'larını bu assembly'den otomatik keşfet ve kaydet
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        return services;
    }
}
