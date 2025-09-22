namespace MilesCarRental.Shared.DTOs.Geo;

/// <summary>
/// Representa una localidad de la ciudad de Bogotá.
/// </summary>
public sealed record LocalidadDto
{
    public int Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public int CiudadId { get; init; }
    public string CiudadNombre { get; init; } = string.Empty;
}
