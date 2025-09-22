using MilesCarRental.Domain.Geo.Entities;

namespace MilesCarRental.Domain.Geo.Repositories;

public interface ILocalidadRepository
{
    Task<List<Localidad>> SearchAsync(string? query, CancellationToken ct = default);
    Task<Localidad?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Localidad?> FindByPointAsync(double lat, double lon, CancellationToken ct = default);
}
