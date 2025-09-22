using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class TokensExpirado
{
    public Guid Id { get; set; }

    public Guid UsuarioId { get; set; }

    public string Token { get; set; } = null!;

    public string? Ip { get; set; }

    public string? UserAgent { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaExpiracion { get; set; }

    public string? Motivo { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
