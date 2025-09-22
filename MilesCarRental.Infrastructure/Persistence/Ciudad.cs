using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Ciudad
{
    public int Id { get; set; }

    public int PaisId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Codigo { get; set; }

    public Geometry? Centro { get; set; }

    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();

    public virtual ICollection<Localidad> Localidads { get; set; } = new List<Localidad>();

    public virtual ICollection<Market> Markets { get; set; } = new List<Market>();

    public virtual Pai Pais { get; set; } = null!;

    public virtual ICollection<Point> Points { get; set; } = new List<Point>();

    public virtual ICollection<PricingRule> PricingRules { get; set; } = new List<PricingRule>();
}
