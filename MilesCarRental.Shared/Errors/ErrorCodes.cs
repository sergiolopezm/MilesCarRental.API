namespace MilesCarRental.Shared.Errors;

/// <summary>
/// Códigos de error comunes utilizados en la API.
/// </summary>
public static class ErrorCodes
{
    // Errores de validación
    public const string ValidationFailed = "validacion_fallida";

    // Errores de autenticación/autorización
    public const string Unauthorized = "no_autorizado";
    public const string Forbidden = "prohibido";

    // Errores de recursos
    public const string NotFound = "no_encontrado";
    public const string Conflict = "conflicto";

    // Errores del servidor
    public const string InternalError = "error_interno";
    public const string ExternalServiceError = "servicio_externo_error";
}
