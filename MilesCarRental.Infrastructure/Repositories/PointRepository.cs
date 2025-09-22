using Microsoft.EntityFrameworkCore;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Infrastructure.Persistence;
using DPoint = MilesCarRental.Domain.Geo.Entities.Point;
using DLocalidad = MilesCarRental.Domain.Geo.Entities.Localidad;
using DBarrioDomain = MilesCarRental.Domain.Geo.Entities.Barrio;

namespace MilesCarRental.Infrastructure.Repositories;

public sealed class PointRepository : IPointRepository
{
    private readonly DBContext _db;
    public PointRepository(DBContext db) => _db = db;

    public async Task<List<DPoint>> GetByAreaAsync(int? localidadId, int? barrioId, byte? typeId, CancellationToken ct = default)
    {
        var q = _db.Points.AsNoTracking().Include(p => p.Localidad).Include(p => p.Barrio).Include(p => p.PointType).AsQueryable();
        if (localidadId.HasValue) q = q.Where(p => p.LocalidadId == localidadId.Value);
        if (barrioId.HasValue) q = q.Where(p => p.BarrioId == barrioId.Value);
        if (typeId.HasValue) q = q.Where(p => p.PointTypeId == typeId.Value);
        var list = await q.OrderBy(p => p.Nombre).Take(500).ToListAsync(ct);
        return list.Select(Map).ToList();
    }

    public async Task<List<DPoint>> GetNearAsync(double lat, double lon, int radiusMeters = 2000, byte? typeId = null, CancellationToken ct = default)
    {
        var gf = NetTopologySuite.NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
        var p = gf.CreatePoint(new NetTopologySuite.Geometries.Coordinate(lon, lat));
        // Aproximación: 1 grado ~ 111,320 metros en el ecuador
        var bufferDegrees = radiusMeters / 111_320.0;
        var area = p.Buffer(bufferDegrees);

        var q = _db.Points.AsNoTracking().Include(x => x.Localidad).Include(x => x.Barrio).Include(x => x.PointType)
            .Where(x => x.Location != null && x.Location.Within(area));
        if (typeId.HasValue) q = q.Where(x => x.PointTypeId == typeId.Value);
        var list = await q.OrderBy(x => x.Nombre).Take(200).ToListAsync(ct);
        return list.Select(Map).ToList();
    }

    private static DPoint Map(MilesCarRental.Infrastructure.Persistence.Point p)
    {
        return new DPoint
        {
            Id = p.Id,
            LocalidadId = p.LocalidadId,
            BarrioId = p.BarrioId,
            PointTypeId = p.PointTypeId,
            Nombre = p.Nombre,
            Address = p.Address,
            Lat = p.Location?.Coordinate?.Y,
            Lon = p.Location?.Coordinate?.X,
            Localidad = p.Localidad == null ? null : new DLocalidad { Id = p.Localidad.Id, Nombre = p.Localidad.Nombre, Codigo = p.Localidad.Codigo ?? string.Empty, CiudadId = p.Localidad.CiudadId },
            Barrio = p.Barrio == null ? null : new DBarrioDomain { Id = p.Barrio.Id, Nombre = p.Barrio.Nombre, Codigo = p.Barrio.Codigo ?? string.Empty, LocalidadId = p.Barrio.LocalidadId }
        };
    }
}
