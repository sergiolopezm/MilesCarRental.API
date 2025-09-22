using MediatR;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.ResolvePoint;

/// <summary>
/// Resolver coordenadas a su área (localidad/barrio).
/// </summary>
public sealed record ResolvePointQuery(double Lat, double Lon) : IRequest<LocationAreaDto?>;
