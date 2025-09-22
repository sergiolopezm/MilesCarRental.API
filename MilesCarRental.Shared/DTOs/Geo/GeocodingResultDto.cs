namespace MilesCarRental.Shared.DTOs.Geo;

/// <summary>
/// Resultado de geocodificación provisto por un servicio externo (p. ej., Nominatim).
/// </summary>
public sealed record GeocodingResultDto
{
    /// <summary>
    /// Nombre completo de la ubicación (display name).
    /// </summary>
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>
    /// Latitud de la ubicación.
    /// </summary>
    public double Lat { get; init; }

    /// <summary>
    /// Longitud de la ubicación.
    /// </summary>
    public double Lon { get; init; }
}
