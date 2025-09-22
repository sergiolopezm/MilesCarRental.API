using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Market
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int? CiudadId { get; set; }

    public int? LocalidadId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Ciudad? Ciudad { get; set; }

    public virtual Localidad? Localidad { get; set; }

    public virtual ICollection<Point> Points { get; set; } = new List<Point>();
}
