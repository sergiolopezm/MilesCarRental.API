using System.Security.Cryptography;
using System.Text;

namespace MilesCarRental.Util
{
    /// <summary>
    /// Utilidades para hashing criptográfico y no-criptográfico.
    /// - SHA256/SHA512/MD5 para huellas o firmas no reversibles.
    /// - HMAC-SHA256 con secreto para integridad/autenticidad.
    /// - PBKDF2 (HMACSHA256) para almacenamiento de contraseñas.
    /// </summary>
    public static class HashingHelper
    {
        /// <summary>
        /// Calcula el hash SHA-256 en formato hexadecimal minúsculo.
        /// </summary>
        public static string ComputeSha256(string input)
        {
            if (input is null) throw new ArgumentNullException(nameof(input));
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha.ComputeHash(bytes);
            return ToHex(hash);
        }

        /// <summary>
        /// Calcula el hash SHA-512 en formato hexadecimal minúsculo.
        /// </summary>
        public static string ComputeSha512(string input)
        {
            if (input is null) throw new ArgumentNullException(nameof(input));
            using var sha = SHA512.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha.ComputeHash(bytes);
            return ToHex(hash);
        }

        /// <summary>
        /// Calcula MD5 en hexadecimal (NO usar para seguridad, solo huellas/caché).
        /// </summary>
        public static string ComputeMd5(string input)
        {
            if (input is null) throw new ArgumentNullException(nameof(input));
            using var md5 = MD5.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = md5.ComputeHash(bytes);
            return ToHex(hash);
        }

        /// <summary>
        /// Calcula HMAC-SHA256 y retorna Base64. Útil para firmas.
        /// </summary>
        public static string ComputeHmacSha256(string data, string secret)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (secret is null) throw new ArgumentNullException(nameof(secret));
            var key = Encoding.UTF8.GetBytes(secret);
            using var hmac = new HMACSHA256(key);
            var bytes = Encoding.UTF8.GetBytes(data);
            var mac = hmac.ComputeHash(bytes);
            return Convert.ToBase64String(mac);
        }

        /// <summary>
        /// Genera hash de contraseña usando PBKDF2 (HMACSHA256) con salt aleatoria.
        /// Formato: "PBKDF2$HMACSHA256${iterations}${saltBase64}${hashBase64}".
        /// </summary>
        public static string HashPasswordPbkdf2(string password, int iterations = 100_000, int saltSize = 16, int derivedKeySize = 32)
        {
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Password no puede ser vacío", nameof(password));
            if (iterations <= 0) throw new ArgumentOutOfRangeException(nameof(iterations));
            if (saltSize <= 0) throw new ArgumentOutOfRangeException(nameof(saltSize));
            if (derivedKeySize <= 0) throw new ArgumentOutOfRangeException(nameof(derivedKeySize));

            var salt = RandomNumberGenerator.GetBytes(saltSize);
            var dk = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, derivedKeySize);

            var saltB64 = Convert.ToBase64String(salt);
            var hashB64 = Convert.ToBase64String(dk);
            return $"PBKDF2$HMACSHA256${iterations}${saltB64}${hashB64}";
        }

        /// <summary>
        /// Verifica una contraseña en texto plano contra un hash PBKDF2 generado por <see cref="HashPasswordPbkdf2"/>.
        /// </summary>
        public static bool VerifyPasswordPbkdf2(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Password no puede ser vacío", nameof(password));
            if (string.IsNullOrWhiteSpace(storedHash)) throw new ArgumentException("Hash almacenado inválido", nameof(storedHash));

            // Espera formato: PBKDF2$HMACSHA256$iterations$salt$hash
            var parts = storedHash.Split('$', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 5 || !string.Equals(parts[0], "PBKDF2", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Formato de hash desconocido", nameof(storedHash));
            if (!string.Equals(parts[1], "HMACSHA256", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Algoritmo no soportado", nameof(storedHash));
            if (!int.TryParse(parts[2], out var iterations) || iterations <= 0)
                throw new ArgumentException("Iteraciones inválidas", nameof(storedHash));

            var salt = Convert.FromBase64String(parts[3]);
            var expected = Convert.FromBase64String(parts[4]);

            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

            return FixedTimeEquals(actual, expected);
        }

        private static string ToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        /// <summary>
        /// Comparación en tiempo constante para prevenir timing attacks.
        /// </summary>
        private static bool FixedTimeEquals(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b)
        {
            if (a.Length != b.Length) return false;
            var diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
