namespace MilesCarRental.Shared.Constants;

/// <summary>
/// Conjunto de constantes globales utilizadas en la aplicación.
/// </summary>
public static class AppConstants
{
    /// <summary>
    /// Formato estándar para fechas ISO (UTC) en respuestas.
    /// </summary>
    public const string IsoDateTimeFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";

    /// <summary>
    /// User-Agent por defecto para llamadas a Nominatim.
    /// </summary>
    public const string DefaultUserAgent = "MilesCarRental/1.0 (prueba.tecnica@miles.local)";

    /// <summary>
    /// Límite de resultados por defecto para listados.
    /// </summary>
    public const int DefaultPageSize = 20;
}
