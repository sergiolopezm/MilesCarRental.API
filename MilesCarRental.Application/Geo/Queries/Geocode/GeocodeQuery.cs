using System.Collections.Generic;
using MediatR;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.Geocode;

/// <summary>
/// Consulta de geocodificación por texto.
/// </summary>
public sealed record GeocodeQuery(string Query) : IRequest<List<GeocodingResultDto>>;
