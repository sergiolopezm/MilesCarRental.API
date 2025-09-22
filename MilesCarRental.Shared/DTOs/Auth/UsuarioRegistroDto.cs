namespace MilesCarRental.Shared.DTOs.Auth;

/// <summary>
/// Datos requeridos para registrar un nuevo usuario usando correo y contraseña.
/// </summary>
public sealed record UsuarioRegistroDto
{
    /// <summary>
    /// Correo electrónico del usuario.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Contraseña elegida por el usuario.
    /// </summary>
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Nombre completo del usuario.
    /// </summary>
    public string NombreCompleto { get; init; } = string.Empty;
}
