using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class JobRun
{
    public long Id { get; set; }

    public string JobName { get; set; } = null!;

    public string? JobType { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public string? Status { get; set; }

    public int? ProcessedRecords { get; set; }

    public string? Detail { get; set; }

    public string? ErrorDetails { get; set; }
}
