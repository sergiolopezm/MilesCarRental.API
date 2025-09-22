using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Shared.DTOs.Geo;
using MilesCarRental.Shared.Enums;

namespace MilesCarRental.Application.Rental.Queries.GetPoints;

public sealed class GetPointsQueryHandler : IRequestHandler<GetPointsQuery, List<PointDto>>
{
    private readonly IPointRepository _repo;
    public GetPointsQueryHandler(IPointRepository repo) { _repo = repo; }

    public async Task<List<PointDto>> Handle(GetPointsQuery request, CancellationToken cancellationToken)
    {
        if (request.NearLat.HasValue && request.NearLon.HasValue)
        {
            var nearby = await _repo.GetNearAsync(request.NearLat.Value, request.NearLon.Value, request.RadiusMeters, request.PointType.HasValue ? (byte?) (byte)request.PointType.Value : null, cancellationToken);
            return nearby.Select(Map).ToList();
        }
        var list = await _repo.GetByAreaAsync(request.LocalidadId, request.BarrioId, request.PointType.HasValue ? (byte?) (byte)request.PointType.Value : null, cancellationToken);
        return list.Select(Map).ToList();
    }

    private static PointDto Map(MilesCarRental.Domain.Geo.Entities.Point p)
    {
        return new PointDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Address = p.Address,
            Lat = p.Lat ?? 0,
            Lon = p.Lon ?? 0,
            PointTypeId = (PointType) p.PointTypeId
        };
    }
}
