using Microsoft.EntityFrameworkCore;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Infrastructure.Persistence;

namespace MilesCarRental.Infrastructure.Repositories;

public sealed class SpatialCacheRepository : ISpatialCacheRepository
{
    private readonly DBContext _db;
    public SpatialCacheRepository(DBContext db) => _db = db;

    public async Task<object?> GetByEntityAsync(string entityType, string entityCode, CancellationToken ct = default)
    {
        var item = await _db.SpatialCaches.AsNoTracking().FirstOrDefaultAsync(x => x.EntityType == entityType && x.EntityCode == entityCode, ct);
        return item; // devolvemos el registro EF; Application puede proyectar si hace falta
    }

    public async Task AddOrUpdateAsync(object entity, CancellationToken ct = default)
    {
        if (entity is not SpatialCache cache)
            throw new ArgumentException("entity must be SpatialCache", nameof(entity));

        var existing = await _db.SpatialCaches.FirstOrDefaultAsync(x => x.EntityType == cache.EntityType && x.EntityCode == cache.EntityCode, ct);
        if (existing is null)
        {
            await _db.SpatialCaches.AddAsync(cache, ct);
        }
        else
        {
            existing.Geometry = cache.Geometry;
            existing.RawGeoJson = cache.RawGeoJson;
            existing.SourceUrl = cache.SourceUrl;
            existing.ParentEntityCode = cache.ParentEntityCode;
            existing.ExpiresAt = cache.ExpiresAt;
            existing.LastUsed = DateTime.UtcNow;
            existing.HitCount = existing.HitCount + 1;
            _db.SpatialCaches.Update(existing);
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> ContainsPointAsync(double lat, double lon, string entityType, CancellationToken ct = default)
    {
        var gf = NetTopologySuite.NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
        var p = gf.CreatePoint(new NetTopologySuite.Geometries.Coordinate(lon, lat));
        return await _db.SpatialCaches.AsNoTracking().AnyAsync(x => x.EntityType == entityType && x.Geometry != null && x.Geometry.Contains(p), ct);
    }
}
