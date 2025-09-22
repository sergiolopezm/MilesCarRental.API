using System.Collections.Generic;
using MediatR;
using MilesCarRental.Shared.DTOs.Rental;

namespace MilesCarRental.Application.Rental.Queries.GetVehicleCategories;

public sealed record GetVehicleCategoriesQuery() : IRequest<List<VehicleCategoryDto>>;
