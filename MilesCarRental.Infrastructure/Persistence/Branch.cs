using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Branch
{
    public int Id { get; set; }

    public int CiudadId { get; set; }

    public string Nombre { get; set; } = null!;

    public Geometry? Location { get; set; }

    public bool IsActive { get; set; }

    public int? LocalidadId { get; set; }

    public virtual Ciudad Ciudad { get; set; } = null!;

    public virtual Localidad? Localidad { get; set; }

    public virtual ICollection<FleetStock> FleetStocks { get; set; } = new List<FleetStock>();
}
