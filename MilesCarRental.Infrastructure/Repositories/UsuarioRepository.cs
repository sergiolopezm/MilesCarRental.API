using Microsoft.EntityFrameworkCore;
using DomainUsuario = MilesCarRental.Domain.Auth.Usuario;
using MilesCarRental.Domain.Auth.Repositories;
using MilesCarRental.Infrastructure.Persistence;

namespace MilesCarRental.Infrastructure.Repositories;

public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly DBContext _db;
    public UsuarioRepository(DBContext db) => _db = db;

    public async Task<DomainUsuario?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;

        var e = await _db.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == email && x.Activo, ct);

        if (e is null) return null;

        return new DomainUsuario
        {
            Id = e.Id,
            Email = e.Email,
            EmailConfirmado = e.EmailConfirmado,
            Nombre = e.Nombre,
            Apellido = e.Apellido,
            HashPassword = e.HashPassword,
            Salt = e.Salt,
            RolId = e.RolId,
            Activo = e.Activo,
            FechaCreacion = e.FechaCreacion
        };
    }
}
