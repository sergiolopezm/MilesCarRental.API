namespace MilesCarRental.Domain.Geo.Repositories;

public interface ISpatialCacheRepository
{
    Task<object?> GetByEntityAsync(string entityType, string entityCode, CancellationToken ct = default);
    Task AddOrUpdateAsync(object entity, CancellationToken ct = default);
    Task<bool> ContainsPointAsync(double lat, double lon, string entityType, CancellationToken ct = default);
}
