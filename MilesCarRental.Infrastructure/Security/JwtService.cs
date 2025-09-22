using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MilesCarRental.Domain.Services;

namespace MilesCarRental.Infrastructure.Security;

public sealed class JwtService : IJwtService
{
    private readonly IConfiguration _config;
    public JwtService(IConfiguration config) => _config = config;

    public string CreateToken(Guid userId, string email, IEnumerable<string> roles, DateTime expiresAtUtc)
    {
        var issuer = _config["JwtSettings:Issuer"] ?? string.Empty;
        var audience = _config["JwtSettings:Audience"] ?? string.Empty;
        var keyStr = _config["JwtSettings:Key"] ?? throw new InvalidOperationException("JwtSettings:Key no configurado");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, email)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAtUtc,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string CreateToken(Guid userId, string email, IEnumerable<string> roles)
    {
        var minutos = int.TryParse(_config["JwtSettings:TiempoExpiracionMinutos"], out var m) ? m : 30;
        return CreateToken(userId, email, roles, DateTime.UtcNow.AddMinutes(minutos));
    }
}
