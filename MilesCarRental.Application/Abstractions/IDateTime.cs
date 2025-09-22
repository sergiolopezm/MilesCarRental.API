using System;

namespace MilesCarRental.Application.Abstractions;

/// <summary>
/// Reloj del sistema para facilitar pruebas y consistencia de zona horaria.
/// </summary>
public interface IDateTime
{
    DateTime UtcNow { get; }
}
