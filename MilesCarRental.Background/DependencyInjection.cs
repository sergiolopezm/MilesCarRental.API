using MilesCarRental.Background.Jobs;
using Microsoft.Extensions.DependencyInjection;

namespace MilesCarRental.Background;

public static class DependencyInjection
{
    public static IServiceCollection AddBackground(this IServiceCollection services)
    {
        services.AddHostedService<CacheWarmupJob>();
        services.AddHostedService<CacheCleanupJob>();
        return services;
    }
}
