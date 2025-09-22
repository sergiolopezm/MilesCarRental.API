using MilesCarRental.Shared.Enums;

namespace MilesCarRental.Shared.DTOs.Geo;

/// <summary>
/// Punto geográfico para operaciones de recogida y/o devolución.
/// </summary>
public sealed record PointDto
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string? Address { get; init; }
    public double Lat { get; init; }
    public double Lon { get; init; }
    public PointType PointTypeId { get; init; }
}
