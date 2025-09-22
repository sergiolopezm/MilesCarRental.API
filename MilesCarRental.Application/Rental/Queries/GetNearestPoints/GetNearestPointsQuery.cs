using MediatorRequest = MediatR.IRequest<MilesCarRental.Application.Rental.Queries.GetNearestPoints.NearestPointsResult>;

namespace MilesCarRental.Application.Rental.Queries.GetNearestPoints;

public sealed record GetNearestPointsQuery(int LocalidadId, int? BarrioId = null) : MediatorRequest;