using Microsoft.EntityFrameworkCore;
using MilesCarRental.Domain.Rental.Repositories;
using MilesCarRental.Infrastructure.Persistence;

namespace MilesCarRental.Infrastructure.Repositories;

public sealed class VehicleCategoryRepository : IVehicleCategoryRepository
{
    private readonly DBContext _db;
    public VehicleCategoryRepository(DBContext db) { _db = db; }

    public Task<List<(int Id, string Name, string? Description)>> GetAllAsync(CancellationToken ct = default)
        => _db.VehicleCategories.AsNoTracking().OrderBy(x => x.Name)
            .Select(vc => new ValueTuple<int, string, string?>(vc.Id, vc.Name, vc.Description))
            .ToListAsync(ct);
}
