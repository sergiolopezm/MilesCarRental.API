namespace MilesCarRental.Domain.Services;

public interface ICustomLoggerFactory
{
    Task LogInformationAsync(string? usuarioId, string? ip, string accion, string? detalle = null);
    Task LogWarningAsync(string? usuarioId, string? ip, string accion, string? detalle = null);
    Task LogErrorAsync(string? usuarioId, string? ip, string accion, string? detalle = null);
    Task LogAsync(string nivel, string? usuarioId, string? ip, string accion, string? detalle = null);
}