using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class EmailVerificationToken
{
    public Guid Id { get; set; }

    public Guid UsuarioId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime? UsedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
