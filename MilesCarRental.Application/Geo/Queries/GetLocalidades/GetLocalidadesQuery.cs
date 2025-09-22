using System.Collections.Generic;
using MediatR;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.GetLocalidades;

/// <summary>
/// Consulta de localidades por texto.
/// </summary>
public sealed record GetLocalidadesQuery(string? Query) : IRequest<List<LocalidadDto>>;
