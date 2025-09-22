using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class UserExternalLogin
{
    public long Id { get; set; }

    public Guid UsuarioId { get; set; }

    public byte ProviderId { get; set; }

    public string ExternalUserId { get; set; } = null!;

    public string? Email { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual AuthProvider Provider { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
