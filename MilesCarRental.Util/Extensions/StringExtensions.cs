using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MilesCarRental.Util.Extensions
{
    /// <summary>
    /// Extensiones seguras y de alto rendimiento para string.
    /// Nota: utilidades neutrales; reglas de negocio deben vivir en Application con FluentValidation.
    /// </summary>
    public static partial class StringExtensions
    {
        private static readonly Regex MultiWhitespaceRegex = new("\\s+", RegexOptions.Compiled);
        private static readonly Regex NonSlugRegex = new("[^a-z0-9-]", RegexOptions.Compiled);

        /// <summary>
        /// Devuelve input.Trim() o string.Empty si input es null.
        /// </summary>
        public static string TrimSafe(this string? input) => input?.Trim() ?? string.Empty;

        /// <summary>
        /// Retorna null si la cadena es null/vacía o solo espacios; de lo contrario retorna Trim().
        /// </summary>
        public static string? NullIfEmpty(this string? input)
        {
            return string.IsNullOrWhiteSpace(input) ? null : input!.Trim();
        }

        /// <summary>
        /// Colapsa espacios múltiples a uno solo y hace Trim. Si input es null -> string.Empty.
        /// </summary>
        public static string NormalizeWhitespace(this string? input)
        {
            if (input is null) return string.Empty;
            var trimmed = input.Trim();
            return MultiWhitespaceRegex.Replace(trimmed, " ");
        }

        /// <summary>
        /// Remueve diacríticos (acentos) usando normalización Unicode FormD.
        /// </summary>
        public static string RemoveDiacritics(this string? text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);
            foreach (var c in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>
        /// Convierte a un slug web-safe: lower, sin acentos, espacios a '-', y solo [a-z0-9-].
        /// </summary>
        public static string ToSlug(this string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var t = text.RemoveDiacritics().ToLowerInvariant();
            t = MultiWhitespaceRegex.Replace(t, " ");
            t = t.Replace(' ', '-');
            t = NonSlugRegex.Replace(t, string.Empty);
            // Colapsar posibles repeticiones de '-'
            while (t.Contains("--", StringComparison.Ordinal))
                t = t.Replace("--", "-", StringComparison.Ordinal);
            return t.Trim('-');
        }

        /// <summary>
        /// Corta de forma segura a maxLength, agregando sufijo opcional si fue truncado.
        /// </summary>
        public static string Truncate(this string? text, int maxLength, string suffix = "")
        {
            if (maxLength < 0) throw new ArgumentOutOfRangeException(nameof(maxLength));
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (text.Length <= maxLength) return text;
            var take = Math.Max(0, maxLength - suffix.Length);
            return text.Substring(0, take) + suffix;
        }

        /// <summary>
        /// Devuelve un título simple (Title Case) respetando cultura invariante.
        /// </summary>
        public static string ToTitleCase(this string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text.ToLowerInvariant());
        }

        /// <summary>
        /// Substring seguro: no lanza si los índices se salen; ajusta al límite.
        /// </summary>
        public static string SafeSubstring(this string? text, int startIndex, int length)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (startIndex < 0) startIndex = 0;
            if (startIndex >= text.Length) return string.Empty;
            if (length < 0) return string.Empty;
            var maxLen = Math.Min(length, text.Length - startIndex);
            return text.Substring(startIndex, maxLen);
        }

        /// <summary>
        /// Comparación ignore-case invariante.
        /// </summary>
        public static bool EqualsIgnoreCase(this string? a, string? b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Reemplaza CRLF/CR por LF para normalizar saltos de línea.
        /// </summary>
        public static string NormalizeNewLines(this string? text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Replace("\r\n", "\n", StringComparison.Ordinal)
                       .Replace("\r", "\n", StringComparison.Ordinal);
        }
    }
}
