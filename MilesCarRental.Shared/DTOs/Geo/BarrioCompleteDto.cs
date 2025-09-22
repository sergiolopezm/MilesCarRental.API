namespace MilesCarRental.Shared.DTOs.Geo;

/// <summary>
/// DTO completo de barrio con información geométrica desde IDECA
/// </summary>
public class BarrioCompleteDto
{
    public string Codigo { get; set; } = string.Empty; // SCACODIGO
    public string Nombre { get; set; } = string.Empty; // SCANOMBRE
    public string Tipo { get; set; } = string.Empty;   // SCATIPO
    public int LocalidadId { get; set; }
    public string LocalidadNombre { get; set; } = string.Empty;
    public BarrioGeometry? Geometry { get; set; }
}

/// <summary>
/// Geometría de barrio en formato GeoJSON/ArcGIS
/// </summary>
public class BarrioGeometry
{
    public string Type { get; set; } = string.Empty; // "Feature", "Polygon", etc.
    public List<List<List<double>>>? Coordinates { get; set; } // Para GeoJSON
    public List<List<List<double>>>? Rings { get; set; }       // Para ArcGIS
    public SpatialReference? SpatialReference { get; set; }
}