using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class VehicleCategory
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public byte? Seats { get; set; }

    public byte? Doors { get; set; }

    public string? Transmission { get; set; }

    public bool? AirConditioning { get; set; }

    public string? ImageUrl { get; set; }

    public virtual ICollection<FleetStock> FleetStocks { get; set; } = new List<FleetStock>();

    public virtual ICollection<PricingRule> PricingRules { get; set; } = new List<PricingRule>();

    public virtual ICollection<Quote> Quotes { get; set; } = new List<Quote>();

    public virtual ICollection<VehicleModel> VehicleModels { get; set; } = new List<VehicleModel>();
}
