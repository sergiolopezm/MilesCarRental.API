namespace MilesCarRental.Shared.DTOs.Auth;

/// <summary>
/// Representa un token de acceso emitido por el sistema de autenticación.
/// </summary>
public sealed record TokenDto
{
    /// <summary>
    /// Token de acceso (normalmente tipo JWT).
    /// </summary>
    public string AccessToken { get; init; } = string.Empty;

    /// <summary>
    /// Tipo del token (por defecto "Bearer").
    /// </summary>
    public string TokenType { get; init; } = "Bearer";

    /// <summary>
    /// Fecha/hora (UTC) de expiración del token.
    /// </summary>
    public DateTime ExpiresAt { get; init; }

    /// <summary>
    /// Token de refresco (si aplica).
    /// </summary>
    public string? RefreshToken { get; init; }
}
