using MediatorRequest = MediatR.IRequest<MilesCarRental.Application.Rental.Queries.GetVehiclesByLocalidad.VehicleAvailabilityResult>;

namespace MilesCarRental.Application.Rental.Queries.GetVehiclesByLocalidad;

public sealed record GetVehiclesByLocalidadQuery(int LocalidadId) : MediatorRequest;