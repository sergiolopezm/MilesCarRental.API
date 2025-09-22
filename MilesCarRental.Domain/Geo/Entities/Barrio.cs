using MilesCarRental.Domain.Common;

namespace MilesCarRental.Domain.Geo.Entities;

public class Barrio : AuditableEntity
{
    public int LocalidadId { get; set; }
    public string Codigo { get; set; } = string.Empty; // COD_POLBAR
    public string Nombre { get; set; } = string.Empty; // BARRIOCOMU
    public int? CacheEntityId { get; set; }
    public bool Activo { get; set; } = true;

    public Localidad Localidad { get; set; } = null!;
}
