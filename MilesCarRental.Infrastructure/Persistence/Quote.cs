using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Quote
{
    public long Id { get; set; }

    public Guid? UsuarioId { get; set; }

    public int PickupPointId { get; set; }

    public int DropoffPointId { get; set; }

    public int CategoryId { get; set; }

    public DateTime PickupAt { get; set; }

    public DateTime DropoffAt { get; set; }

    public int? Days { get; set; }

    public decimal BasePrice { get; set; }

    public decimal Taxes { get; set; }

    public decimal OneWayFee { get; set; }

    public decimal Total { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Source { get; set; }

    public virtual VehicleCategory Category { get; set; } = null!;

    public virtual Point DropoffPoint { get; set; } = null!;

    public virtual Point PickupPoint { get; set; } = null!;

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
