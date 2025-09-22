using MilesCarRental.Domain.Services;
using MilesCarRental.Util;

namespace MilesCarRental.Infrastructure.Security;

public sealed class PasswordHasher : IPasswordHasher
{
    public string Hash(string password) => HashingHelper.HashPasswordPbkdf2(password);
    public bool Verify(string password, string hash) => HashingHelper.VerifyPasswordPbkdf2(password, hash);
}
