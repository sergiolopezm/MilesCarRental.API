namespace MilesCarRental.Shared.RequestsResponses;

/// <summary>
/// Solicitud para resolver un punto geográfico a su área (localidad/barrio).
/// </summary>
public sealed record ResolvePointRequest(double Lat, double Lon);
