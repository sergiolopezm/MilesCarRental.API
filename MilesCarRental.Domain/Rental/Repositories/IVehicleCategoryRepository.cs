namespace MilesCarRental.Domain.Rental.Repositories;

public interface IVehicleCategoryRepository
{
    Task<List<(int Id, string Name, string? Description)>> GetAllAsync(CancellationToken ct = default);
}
