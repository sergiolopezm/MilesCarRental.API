using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using MilesCarRental.Domain.Rental.Repositories;
using MilesCarRental.Shared.DTOs.Rental;

namespace MilesCarRental.Application.Rental.Queries.GetVehicleCategories;

public sealed class GetVehicleCategoriesQueryHandler : IRequestHandler<GetVehicleCategoriesQuery, List<VehicleCategoryDto>>
{
    private readonly IVehicleCategoryRepository _repo;

    public GetVehicleCategoriesQueryHandler(IVehicleCategoryRepository repo) { _repo = repo; }

    public async Task<List<VehicleCategoryDto>> Handle(GetVehicleCategoriesQuery request, CancellationToken cancellationToken)
    {
        var list = await _repo.GetAllAsync(cancellationToken);
        var result = new List<VehicleCategoryDto>(list.Count);
        foreach (var item in list)
        {
            result.Add(new VehicleCategoryDto { Id = item.Id, Name = item.Name, Description = item.Description ?? string.Empty });
        }
        return result;
    }
}
