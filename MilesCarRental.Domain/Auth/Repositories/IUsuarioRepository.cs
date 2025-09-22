using MilesCarRental.Domain.Auth;

namespace MilesCarRental.Domain.Auth.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct = default);
}
