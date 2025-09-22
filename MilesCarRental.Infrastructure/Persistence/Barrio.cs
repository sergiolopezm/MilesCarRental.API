using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Barrio
{
    public int Id { get; set; }

    public int LocalidadId { get; set; }

    public string? Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public Geometry? Geom { get; set; }

    public int? CacheEntityId { get; set; }

    public bool Activo { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual SpatialCache? CacheEntity { get; set; }

    public virtual Localidad Localidad { get; set; } = null!;

    public virtual ICollection<Point> Points { get; set; } = new List<Point>();
}
