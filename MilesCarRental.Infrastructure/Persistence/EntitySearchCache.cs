using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class EntitySearchCache
{
    public long Id { get; set; }

    public string EntityType { get; set; } = null!;

    public string SearchQuery { get; set; } = null!;

    public byte[]? QueryHash { get; set; }

    public string ResultsJson { get; set; } = null!;

    public int ResultCount { get; set; }

    public DateTime CachedAt { get; set; }

    public DateTime LastUsed { get; set; }

    public int HitCount { get; set; }

    public DateTime? ExpiresAt { get; set; }
}
