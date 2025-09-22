using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class ApiRequestLog
{
    public long Id { get; set; }

    public int EndpointId { get; set; }

    public string RequestUrl { get; set; } = null!;

    public DateTime RequestedAt { get; set; }

    public int? ResponseTimeMs { get; set; }

    public int? StatusCode { get; set; }

    public string? ErrorMessage { get; set; }

    public virtual ApiEndpoint Endpoint { get; set; } = null!;
}
