namespace MilesCarRental.Domain.Services;

public interface IJwtService
{
    /// <summary>
    /// Crea un JWT firmando con la configuración actual y con una expiración específica.
    /// </summary>
    string CreateToken(Guid userId, string email, IEnumerable<string> roles, DateTime expiresAtUtc);

    /// <summary>
    /// Crea un JWT usando la expiración por defecto configurada (appsettings: JwtSettings.TiempoExpiracionMinutos).
    /// </summary>
    string CreateToken(Guid userId, string email, IEnumerable<string> roles);
}
