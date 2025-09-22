using System;

namespace MilesCarRental.Shared.DTOs.Rental;

/// <summary>
/// Resultado de una cotización de alquiler calculada por el sistema.
/// </summary>
public sealed record QuoteDto
{
    public long Id { get; init; }
    public int PickupPointId { get; init; }
    public string PickupPointName { get; init; } = string.Empty;
    public int DropoffPointId { get; init; }
    public string DropoffPointName { get; init; } = string.Empty;
    public int CategoryId { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public DateTime PickupAt { get; init; }
    public DateTime DropoffAt { get; init; }
    public int Days { get; init; }
    public decimal BasePrice { get; init; }
    public decimal Taxes { get; init; }
    public decimal OneWayFee { get; init; }
    public decimal Total { get; init; }
}
