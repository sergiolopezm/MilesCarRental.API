using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Vehicle
{
    public int Id { get; set; }

    public int ModelId { get; set; }

    public short? Year { get; set; }

    public string? Plate { get; set; }

    public string? Vin { get; set; }

    public string Status { get; set; } = null!;

    public virtual VehicleModel Model { get; set; } = null!;
}
