namespace MilesCarRental.Shared.Errors;

/// <summary>
/// Modelo estándar de error para respuestas de la API.
/// </summary>
public sealed record ApiError
{
    /// <summary>
    /// Código de error único y estable para identificación programática.
    /// </summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// Mensaje amigable para el usuario (en español).
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// Detalles adicionales para diagnóstico (opcional, no exponer información sensible).
    /// </summary>
    public string? Details { get; init; }
}
