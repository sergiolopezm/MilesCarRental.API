using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Localidad
{
    public int Id { get; set; }

    public int CiudadId { get; set; }

    public string? Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public Geometry? Geom { get; set; }

    public int? CacheEntityId { get; set; }

    public double? AreaHa { get; set; }

    public bool Activo { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Barrio> Barrios { get; set; } = new List<Barrio>();

    public virtual SpatialCache? CacheEntity { get; set; }

    public virtual Ciudad Ciudad { get; set; } = null!;

    public virtual ICollection<Market> Markets { get; set; } = new List<Market>();

    public virtual ICollection<Point> Points { get; set; } = new List<Point>();

    public virtual ICollection<PricingRule> PricingRules { get; set; } = new List<PricingRule>();
}
