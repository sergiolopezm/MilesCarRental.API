using System;

namespace MilesCarRental.Shared.DTOs.Auth;

/// <summary>
/// Información de perfil público del usuario autenticado.
/// </summary>
public sealed record UsuarioPerfilDto
{
    /// <summary>
    /// Identificador único del usuario.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Correo electrónico del usuario.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Nombre completo del usuario.
    /// </summary>
    public string NombreCompleto { get; init; } = string.Empty;
}
