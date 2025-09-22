using System;

namespace MilesCarRental.Shared.DTOs.Rental;

/// <summary>
/// Representa una reserva confirmada o pre-reserva del sistema.
/// </summary>
public sealed record ReservationDto
{
    public long Id { get; init; }
    public Guid? UsuarioId { get; init; }
    public int PickupPointId { get; init; }
    public int DropoffPointId { get; init; }
    public int CategoryId { get; init; }
    public DateTime PickupAt { get; init; }
    public DateTime DropoffAt { get; init; }
    public decimal Total { get; init; }
}
