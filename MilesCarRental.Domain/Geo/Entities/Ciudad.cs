using MilesCarRental.Domain.Common;

namespace MilesCarRental.Domain.Geo.Entities;

public class Ciudad : BaseEntity
{
    public int PaisId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;

    public Pais Pais { get; set; } = null!;
    public ICollection<Localidad> Localidades { get; set; } = new List<Localidad>();
}
