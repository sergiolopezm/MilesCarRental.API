namespace MilesCarRental.Shared.Enums;

/// <summary>
/// Tipo de punto logístico utilizado para recogida y devolución de vehículos.
/// </summary>
public enum PointType
{
    /// <summary>
    /// Punto de recogida.
    /// </summary>
    Pickup = 1,

    /// <summary>
    /// Punto de devolución.
    /// </summary>
    Dropoff = 2,

    /// <summary>
    /// Punto mixto (permite recogida y devolución).
    /// </summary>
    Both = 3
}
