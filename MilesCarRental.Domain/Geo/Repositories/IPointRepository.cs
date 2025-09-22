using MilesCarRental.Domain.Geo.Entities;

namespace MilesCarRental.Domain.Geo.Repositories;

public interface IPointRepository
{
    Task<List<Point>> GetByAreaAsync(int? localidadId, int? barrioId, byte? typeId, CancellationToken ct = default);
    Task<List<Point>> GetNearAsync(double lat, double lon, int radiusMeters = 2000, byte? typeId = null, CancellationToken ct = default);
}
