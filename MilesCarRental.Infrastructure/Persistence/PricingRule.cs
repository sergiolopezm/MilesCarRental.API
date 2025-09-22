using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class PricingRule
{
    public int Id { get; set; }

    public string? MarketCode { get; set; }

    public int? CiudadId { get; set; }

    public int? LocalidadId { get; set; }

    public int CategoryId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public decimal PricePerDay { get; set; }

    public decimal? OneWayFee { get; set; }

    public decimal TaxesPct { get; set; }

    public virtual VehicleCategory Category { get; set; } = null!;

    public virtual Ciudad? Ciudad { get; set; }

    public virtual Localidad? Localidad { get; set; }
}
