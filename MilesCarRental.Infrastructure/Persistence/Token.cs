using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class Token
{
    public Guid Id { get; set; }

    public Guid UsuarioId { get; set; }

    public string Token1 { get; set; } = null!;

    public string? Ip { get; set; }

    public string? UserAgent { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaExpiracion { get; set; }

    public bool Revocado { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
