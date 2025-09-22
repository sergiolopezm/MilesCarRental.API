using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Reservation
{
    public long Id { get; set; }

    public long QuoteId { get; set; }

    public Guid UsuarioId { get; set; }

    public string ReservationCode { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Quote Quote { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
