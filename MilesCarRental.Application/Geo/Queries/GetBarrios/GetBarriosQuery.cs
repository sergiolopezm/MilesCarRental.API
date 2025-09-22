using System.Collections.Generic;
using MediatR;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.GetBarrios;

/// <summary>
/// Consulta de barrios por texto y opcionalmente filtrados por localidad.
/// </summary>
public sealed record GetBarriosQuery(string? Query, int? LocalidadId) : IRequest<List<BarrioDto>>;
