using MilesCarRental.Domain.Common;

namespace MilesCarRental.Domain.Geo.Entities;

public class Pais : BaseEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public ICollection<Ciudad> Ciudads { get; set; } = new List<Ciudad>();
}
