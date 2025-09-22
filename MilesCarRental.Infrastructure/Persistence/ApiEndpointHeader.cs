using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class ApiEndpointHeader
{
    public int Id { get; set; }
    public int EndpointId { get; set; }
    public string Name { get; set; } = null!;
    public string Value { get; set; } = null!;
    public bool IsSensitive { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual ApiEndpoint Endpoint { get; set; } = null!;
}
