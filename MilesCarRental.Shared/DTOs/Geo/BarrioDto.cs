namespace MilesCarRental.Shared.DTOs.Geo;

/// <summary>
/// Representa un barrio perteneciente a una localidad.
/// </summary>
public sealed record BarrioDto
{
    public int Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public int LocalidadId { get; init; }
    public string LocalidadCodigo { get; init; } = string.Empty;
    public string LocalidadNombre { get; init; } = string.Empty;
}