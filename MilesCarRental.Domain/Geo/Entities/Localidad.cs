using MilesCarRental.Domain.Common;

namespace MilesCarRental.Domain.Geo.Entities;

public class Localidad : AuditableEntity
{
    public int CiudadId { get; set; }
    public string Codigo { get; set; } = string.Empty; // LOCCODIGO
    public string Nombre { get; set; } = string.Empty; // LOCNOMBRE
    public int? CacheEntityId { get; set; }
    public bool Activo { get; set; } = true;

    public Ciudad Ciudad { get; set; } = null!;
    public ICollection<Barrio> Barrios { get; set; } = new List<Barrio>();
    public ICollection<Point> Points { get; set; } = new List<Point>();
}
