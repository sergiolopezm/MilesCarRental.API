using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Abstractions;

/// <summary>
/// Cliente para consultas de geocodificación (Nominatim u otro proveedor).
/// </summary>
public interface INominatimClient
{
    Task<List<GeocodingResultDto>> SearchAsync(string query, CancellationToken ct = default);
    Task<GeocodingResultDto?> ReverseAsync(double lat, double lon, CancellationToken ct = default);
}
