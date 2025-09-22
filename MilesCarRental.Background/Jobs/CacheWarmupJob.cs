using MilesCarRental.Domain.Geo.Repositories;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace MilesCarRental.Background.Jobs;

public sealed class CacheWarmupJob : BackgroundService
{
    private readonly ILogger<CacheWarmupJob> _logger;
    private readonly IServiceProvider _sp;

    public CacheWarmupJob(ILogger<CacheWarmupJob> logger, IServiceProvider sp)
    { _logger = logger; _sp = sp; }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 CacheWarmupJob iniciado");
        
        // Ejecutar una vez al inicio con delay para evitar conflictos de inicio
        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        await ExecuteWarmupTask(stoppingToken);
        
        // Luego ejecutar cada 6 horas
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
                if (!stoppingToken.IsCancellationRequested)
                {
                    await ExecuteWarmupTask(stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("CacheWarmupJob cancelado");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error en CacheWarmupJob");
                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken); // Esperar antes de reintentar
            }
        }
    }

    private async Task ExecuteWarmupTask(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _sp.CreateScope();
            var localidades = scope.ServiceProvider.GetRequiredService<ILocalidadRepository>();
            var barrios = scope.ServiceProvider.GetRequiredService<IBarrioRepository>();
            
            _logger.LogInformation("⚡ Iniciando pre-carga de localidades...");
            await localidades.SearchAsync(null, stoppingToken);
            
            _logger.LogInformation("⚡ Iniciando pre-carga de barrios...");
            await barrios.SearchAsync(null, null, stoppingToken);
            
            _logger.LogInformation("✅ CacheWarmupJob ejecutado correctamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error ejecutando tarea de warmup");
            throw;
        }
    }
}
