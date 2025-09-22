using MediatR;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.GetBarriosByLocalidad;

public sealed record GetBarriosByLocalidadQuery(int LocalidadId) : IRequest<List<BarrioDto>>;