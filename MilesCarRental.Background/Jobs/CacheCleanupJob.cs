using MilesCarRental.Domain.Geo.Repositories;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace MilesCarRental.Background.Jobs;

public sealed class CacheCleanupJob : BackgroundService
{
    private readonly ILogger<CacheCleanupJob> _logger;
    private readonly IServiceProvider _sp;

    public CacheCleanupJob(ILogger<CacheCleanupJob> logger, IServiceProvider sp)
    { _logger = logger; _sp = sp; }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("CacheCleanupJob started");
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _sp.CreateScope();
                // Placeholder: una limpieza concreta requeriría un método específico en el repo.
                var db = scope.ServiceProvider.GetRequiredService<MilesCarRental.Infrastructure.Persistence.DBContext>();
                var expired = db.SpatialCaches.Where(x => x.ExpiresAt != null && x.ExpiresAt < DateTime.UtcNow);
                db.SpatialCaches.RemoveRange(expired);
                await db.SaveChangesAsync(stoppingToken);
                _logger.LogInformation("CacheCleanupJob executed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CacheCleanupJob error");
            }
            await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
        }
    }
}
