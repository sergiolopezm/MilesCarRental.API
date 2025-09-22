namespace MilesCarRental.Shared.DTOs.Auth;

/// <summary>
/// Datos necesarios para autenticar a un usuario mediante correo y contraseña.
/// </summary>
public sealed record UsuarioLoginDto
{
    /// <summary>
    /// Correo electrónico del usuario.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Contraseña en texto claro (debe transmitirse por HTTPS).
    /// </summary>
    public string Password { get; init; } = string.Empty;
}
