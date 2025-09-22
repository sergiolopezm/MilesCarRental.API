namespace MilesCarRental.Domain.Common;

public static class Guard
{
    public static void AgainstNull(object? input, string name)
    {
        if (input is null) throw new ArgumentNullException(name);
    }

    public static void AgainstNullOrWhiteSpace(string? input, string name)
    {
        if (string.IsNullOrWhiteSpace(input)) throw new ArgumentException($"{name} no puede ser vacío", name);
    }
}
