using System.Collections.Generic;
using MediatR;
using MilesCarRental.Shared.DTOs.Geo;
using MilesCarRental.Shared.Enums;

namespace MilesCarRental.Application.Rental.Queries.GetPoints;

/// <summary>
/// Consulta de puntos de recogida/devolución.
/// </summary>
public sealed record GetPointsQuery(int? LocalidadId, int? BarrioId, double? NearLat, double? NearLon, int RadiusMeters, PointType? PointType) : IRequest<List<PointDto>>;
