using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class GeocodingCache
{
    public long Id { get; set; }

    public string Query { get; set; } = null!;

    public string Provider { get; set; } = null!;

    public byte[]? QueryHash { get; set; }

    public double Lat { get; set; }

    public double Lon { get; set; }

    public string? DisplayName { get; set; }

    public string? AddressComponents { get; set; }

    public string? BoundingBox { get; set; }

    public string? RawJson { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime LastUsed { get; set; }

    public int HitCount { get; set; }

    public DateTime? ExpiresAt { get; set; }
}
