using Microsoft.EntityFrameworkCore;
using MilesCarRental.Domain.Auth.Repositories;
using MilesCarRental.Infrastructure.Persistence;

namespace MilesCarRental.Infrastructure.Repositories;

public sealed class LogRepository : ILogRepository
{
    private readonly DBContext _db;

    public LogRepository(DBContext db)
    {
        _db = db;
    }

    public async Task LogAsync(string nivel, string? usuarioId, string? ip, string? accion, string? detalle, CancellationToken ct = default)
    {
        try
        {
            var log = new Log
            {
                Fecha = DateTime.UtcNow,
                Nivel = nivel,
                UsuarioId = !string.IsNullOrEmpty(usuarioId) ? Guid.Parse(usuarioId) : null,
                Ip = ip,
                Accion = accion,
                Detalle = detalle
            };

            await LogAsync(log, ct);
        }
        catch (Exception)
        {
            // Si falla el logging, no queremos que falle la aplicación
        }
    }

    public async Task LogAsync(object logObj, CancellationToken ct = default)
    {
        try
        {
            if (logObj is Log log)
            {
                _db.Logs.Add(log);
                await _db.SaveChangesAsync(ct);
            }
        }
        catch (Exception)
        {
            // Si falla el logging, no queremos que falle la aplicación
        }
    }

    public async Task<List<object>> GetLogsAsync(DateTime? desde = null, DateTime? hasta = null, string? nivel = null, int take = 100, CancellationToken ct = default)
    {
        var query = _db.Logs.AsNoTracking().AsQueryable();

        if (desde.HasValue)
            query = query.Where(l => l.Fecha >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(l => l.Fecha <= hasta.Value);

        if (!string.IsNullOrEmpty(nivel))
            query = query.Where(l => l.Nivel == nivel);

        return await query
            .OrderByDescending(l => l.Fecha)
            .Take(take)
            .Cast<object>()
            .ToListAsync(ct);
    }
}