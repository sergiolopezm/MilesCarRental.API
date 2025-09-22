namespace MilesCarRental.Domain.Auth.Repositories;

public interface ILogRepository
{
    Task LogAsync(string nivel, string? usuarioId, string? ip, string? accion, string? detalle, CancellationToken ct = default);
    Task LogAsync(object log, CancellationToken ct = default);
    Task<List<object>> GetLogsAsync(DateTime? desde = null, DateTime? hasta = null, string? nivel = null, int take = 100, CancellationToken ct = default);
}