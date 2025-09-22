using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class SpatialCache
{
    public int Id { get; set; }

    public string EntityType { get; set; } = null!;

    public string EntityCode { get; set; } = null!;

    public string EntityName { get; set; } = null!;

    public Geometry Geometry { get; set; } = null!;

    public string SourceUrl { get; set; } = null!;

    public string? RawGeoJson { get; set; }

    public string? ParentEntityCode { get; set; }

    public DateTime CachedAt { get; set; }

    public DateTime LastUsed { get; set; }

    public int HitCount { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public virtual ICollection<Barrio> Barrios { get; set; } = new List<Barrio>();

    public virtual ICollection<Localidad> Localidads { get; set; } = new List<Localidad>();
}
