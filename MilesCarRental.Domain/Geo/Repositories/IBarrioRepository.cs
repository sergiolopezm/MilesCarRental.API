using MilesCarRental.Domain.Geo.Entities;

namespace MilesCarRental.Domain.Geo.Repositories;

public interface IBarrioRepository
{
    Task<List<Barrio>> SearchAsync(string? query, int? localidadId = null, CancellationToken ct = default);
    Task<Barrio?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Barrio?> FindByPointAsync(double lat, double lon, CancellationToken ct = default);
    Task<List<Barrio>> GetBarriosByLocalidadIdAsync(int localidadId, CancellationToken ct = default);
}
