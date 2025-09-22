using System;
using System.Text.RegularExpressions;

namespace MilesCarRental.Util
{
    /// <summary>
    /// Utilidades neutrales de validación y normalización a nivel de util.
    /// Nota de arquitectura:
    /// - Las REGLAS de negocio y validaciones de casos de uso deben vivir en FluentValidation (capa Application).
    /// - Esta clase provee solo helpers genéricos/reutilizables que pueden ser llamados desde los Validators
    ///   (p.ej. .Must(ValidationHelper.IsValidLatitude)). Evitar duplicar reglas entre capas.
    /// </summary>
    public static partial class ValidationHelper
    {
        // Regex compilados para rendimiento
        private static readonly Regex MultiWhitespaceRegex = new("\\s+", RegexOptions.Compiled);
        private static readonly Regex DigitsOnlyRegex = new("^\\d+$", RegexOptions.Compiled);

        /// <summary>
        /// Colapsa espacios en blanco (uno o más) a un solo espacio y hace Trim. Si es null retorna string.Empty.
        /// </summary>
        public static string NormalizeWhitespace(string? input)
        {
            if (input is null) return string.Empty;
            var trimmed = input.Trim();
            return MultiWhitespaceRegex.Replace(trimmed, " ");
        }

        /// <summary>
        /// Retorna null si la cadena es null o está vacía/espacios; en otro caso retorna Trim() de la cadena.
        /// </summary>
        public static string? ToNullIfEmpty(string? input)
        {
            return string.IsNullOrWhiteSpace(input) ? null : input!.Trim();
        }

        /// <summary>
        /// True si la cadena contiene únicamente dígitos 0-9 (al menos 1).
        /// </summary>
        public static bool IsDigitsOnly(string? input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            return DigitsOnlyRegex.IsMatch(input);
        }

        /// <summary>
        /// Devuelve solo los dígitos de la cadena (remueve todo lo demás). Si es null, retorna string.Empty.
        /// </summary>
        public static string ExtractDigits(string? input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            Span<char> buffer = stackalloc char[input.Length];
            var span = input.AsSpan();
            int j = 0;
            for (int i = 0; i < span.Length; i++)
            {
                if (char.IsDigit(span[i])) buffer[j++] = span[i];
            }
            return new string(buffer[..j]);
        }

        /// <summary>
        /// Valida latitud geográfica en rango [-90, 90].
        /// </summary>
        public static bool IsValidLatitude(double value) => value >= -90 && value <= 90;

        /// <summary>
        /// Valida longitud geográfica en rango [-180, 180].
        /// </summary>
        public static bool IsValidLongitude(double value) => value >= -180 && value <= 180;

        /// <summary>
        /// Valida par (lat, lon) ambos en sus rangos válidos.
        /// </summary>
        public static bool IsValidLatLon(double lat, double lon) => IsValidLatitude(lat) && IsValidLongitude(lon);

        /// <summary>
        /// True si end es posterior a start. Si allowEqual = true, permite igualdad.
        /// </summary>
        public static bool IsValidDateRange(DateTime start, DateTime end, bool allowEqual = false)
        {
            return allowEqual ? end >= start : end > start;
        }

        /// <summary>
        /// Convierte una fecha a UTC. Si Kind es Unspecified se asume UTC.
        /// </summary>
        public static DateTime ToUtc(DateTime dt)
        {
            return dt.Kind switch
            {
                DateTimeKind.Utc => dt,
                DateTimeKind.Local => dt.ToUniversalTime(),
                _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc)
            };
        }

        /// <summary>
        /// True si el Guid no es vacío (No default/Empty).
        /// </summary>
        public static bool IsNotEmpty(Guid value) => value != Guid.Empty;
    }
}
