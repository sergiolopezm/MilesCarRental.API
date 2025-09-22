namespace MilesCarRental.Shared.DTOs.Rental;

/// <summary>
/// Categoría de vehículo disponible para alquiler.
/// </summary>
public sealed record VehicleCategoryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
