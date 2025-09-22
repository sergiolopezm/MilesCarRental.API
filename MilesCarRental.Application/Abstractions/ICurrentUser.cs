using System;

namespace MilesCarRental.Application.Abstractions;

/// <summary>
/// Provee información del usuario actual (contexto de solicitud).
/// </summary>
public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
}
