using System.Collections.Generic;
using MediatR;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.GetPoints;

public sealed record GetPointsQuery(int? LocalidadId, int? BarrioId, byte? TypeId) : IRequest<List<PointDto>>;
