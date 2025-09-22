using MilesCarRental.Domain.Common;

namespace MilesCarRental.Domain.Geo.Entities;

public class Point : AuditableEntity
{
    public int? LocalidadId { get; set; }
    public int? BarrioId { get; set; }
    public byte PointTypeId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Address { get; set; }
    public double? Lat { get; set; }
    public double? Lon { get; set; }

    public Localidad? Localidad { get; set; }
    public Barrio? Barrio { get; set; }
    public PointType? PointType { get; set; }
}
