namespace MilesCarRental.Application.Rental.Queries.GetNearestPoints;

public sealed class NearestPointsResult
{
    public int LocalidadId { get; set; }
    public string LocalidadNombre { get; set; } = string.Empty;
    public int? BarrioId { get; set; }
    public string? BarrioNombre { get; set; }
    public bool BarrioHasPuntos { get; set; }
    public List<PointInfo> PuntosEnBarrio { get; set; } = new();
    public List<PointInfo> PuntosCercanos { get; set; } = new();
    public string? Mensaje { get; set; }
}

public sealed class PointInfo
{
    public int PointId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public double Latitud { get; set; }
    public double Longitud { get; set; }
    public int? LocalidadId { get; set; }
    public string? LocalidadNombre { get; set; }
    public int? BarrioId { get; set; }
    public string? BarrioNombre { get; set; }
    public double? DistanciaKm { get; set; }
    public string PointType { get; set; } = string.Empty; // "Pickup" o "Dropoff"
}