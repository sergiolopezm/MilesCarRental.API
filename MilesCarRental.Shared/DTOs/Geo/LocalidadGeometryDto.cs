namespace MilesCarRental.Shared.DTOs.Geo;

/// <summary>
/// DTO que incluye la geometría completa de una localidad desde IDECA
/// </summary>
public class LocalidadGeometryDto
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public LocalidadGeometry? Geometry { get; set; }
}

/// <summary>
/// Geometría de localidad en formato compatible con ArcGIS
/// </summary>
public class LocalidadGeometry
{
    public List<List<List<double>>>? Rings { get; set; }
    public SpatialReference? SpatialReference { get; set; }
}

/// <summary>
/// Referencia espacial
/// </summary>
public class SpatialReference
{
    public int Wkid { get; set; } = 4326;
    public int LatestWkid { get; set; } = 4326;
}