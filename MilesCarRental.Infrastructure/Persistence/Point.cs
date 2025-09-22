using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Point
{
    public int Id { get; set; }

    public int CiudadId { get; set; }

    public int? LocalidadId { get; set; }

    public int? BarrioId { get; set; }

    public byte PointTypeId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Address { get; set; }

    public Geometry Location { get; set; } = null!;

    public string? MarketCode { get; set; }

    public int? MarketId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Barrio? Barrio { get; set; }

    public virtual Ciudad Ciudad { get; set; } = null!;

    public virtual Localidad? Localidad { get; set; }

    public virtual Market? Market { get; set; }

    public virtual PointType PointType { get; set; } = null!;

    public virtual ICollection<Quote> QuoteDropoffPoints { get; set; } = new List<Quote>();

    public virtual ICollection<Quote> QuotePickupPoints { get; set; } = new List<Quote>();
}
