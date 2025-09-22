namespace MilesCarRental.Domain.Auth;

public sealed class Usuario
{
    public Guid Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public bool EmailConfirmado { get; init; }
    public string? Nombre { get; init; }
    public string? Apellido { get; init; }
    public string HashPassword { get; init; } = string.Empty;
    public string? Salt { get; init; }
    public int RolId { get; init; }
    public bool Activo { get; init; }
    public DateTime FechaCreacion { get; init; }
}
