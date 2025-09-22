namespace MilesCarRental.Shared.DTOs.Geo;

/// <summary>
/// Área de ubicación resuelta a partir de coordenadas (localidad/barrio).
/// </summary>
public sealed record LocationAreaDto
{
    public LocalidadDto? Localidad { get; init; }
    public BarrioDto? Barrio { get; init; }
}
