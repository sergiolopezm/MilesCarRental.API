using MediatR;
using MilesCarRental.Domain.Auth.Repositories;
using MilesCarRental.Domain.Services;
using MilesCarRental.Shared.DTOs.Auth;

namespace MilesCarRental.Application.Auth.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtService _jwt;

    public LoginCommandHandler(IUsuarioRepository usuarios, IPasswordHasher hasher, IJwtService jwt)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _usuarios.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null)
            throw new UnauthorizedAccessException("Credenciales inválidas");

        if (!_hasher.Verify(request.Password, user.HashPassword))
            throw new UnauthorizedAccessException("Credenciales inválidas");

        // Roles: por ahora a partir de RolId simple (extensible a múltiples roles)
        var roles = new[] { user.RolId.ToString() };
        var token = _jwt.CreateToken(user.Id, user.Email, roles);

        return new AuthResponseDto
        {
            Token = new TokenDto
            {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresAt = DateTime.UtcNow.AddMinutes(30) // Se alinea con JwtService por defecto
            },
            Usuario = new UsuarioPerfilDto
            {
                Id = user.Id,
                Email = user.Email,
                NombreCompleto = string.Join(' ', new[] { user.Nombre, user.Apellido }.Where(s => !string.IsNullOrWhiteSpace(s)))
            }
        };
    }
}
