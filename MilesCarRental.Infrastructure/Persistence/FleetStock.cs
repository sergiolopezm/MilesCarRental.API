using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class FleetStock
{
    public int Id { get; set; }

    public int BranchId { get; set; }

    public int CategoryId { get; set; }

    public int Quantity { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual VehicleCategory Category { get; set; } = null!;
}
