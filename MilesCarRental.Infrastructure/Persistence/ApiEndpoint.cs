using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class ApiEndpoint
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string BaseUrl { get; set; } = null!;

    public int RateLimitMs { get; set; }

    public byte MaxRetries { get; set; }

    public int TimeoutSeconds { get; set; }

    public bool IsEnabled { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ApiRequestLog> ApiRequestLogs { get; set; } = new List<ApiRequestLog>();

    public virtual ICollection<ApiEndpointHeader> ApiEndpointHeaders { get; set; } = new List<ApiEndpointHeader>();
}
