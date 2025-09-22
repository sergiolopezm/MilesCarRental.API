using MilesCarRental.Domain.Auth.Repositories;
using MilesCarRental.Domain.Services;

namespace MilesCarRental.Infrastructure.Security;

public sealed class CustomLoggerFactory : ICustomLoggerFactory
{
    private readonly ILogRepository _logRepository;

    public CustomLoggerFactory(ILogRepository logRepository)
    {
        _logRepository = logRepository;
    }

    public async Task LogInformationAsync(string? usuarioId, string? ip, string accion, string? detalle = null)
    {
        await LogAsync("INFO", usuarioId, ip, accion, detalle);
    }

    public async Task LogWarningAsync(string? usuarioId, string? ip, string accion, string? detalle = null)
    {
        await LogAsync("WARNING", usuarioId, ip, accion, detalle);
    }

    public async Task LogErrorAsync(string? usuarioId, string? ip, string accion, string? detalle = null)
    {
        await LogAsync("ERROR", usuarioId, ip, accion, detalle);
    }

    public async Task LogAsync(string nivel, string? usuarioId, string? ip, string accion, string? detalle = null)
    {
        await _logRepository.LogAsync(nivel, usuarioId, ip, accion, detalle);
    }
}