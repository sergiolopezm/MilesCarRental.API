namespace MilesCarRental.Shared.DTOs.Auth;

public sealed record AuthResponseDto
{
    public TokenDto Token { get; init; } = new();
    public UsuarioPerfilDto Usuario { get; init; } = new();
}
