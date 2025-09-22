using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using MilesCarRental.Application.Abstractions;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.Geocode;

public sealed class GeocodeQueryHandler : IRequestHandler<GeocodeQuery, List<GeocodingResultDto>>
{
    private readonly INominatimClient _nominatimClient;

    public GeocodeQueryHandler(INominatimClient nominatimClient)
    {
        _nominatimClient = nominatimClient;
    }

    public Task<List<GeocodingResultDto>> Handle(GeocodeQuery request, CancellationToken cancellationToken)
        => _nominatimClient.SearchAsync(request.Query, cancellationToken);
}
