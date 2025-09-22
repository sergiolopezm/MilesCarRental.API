namespace MilesCarRental.Shared.RequestsResponses;

/// <summary>
/// Solicitud para estimar el precio de un alquiler.
/// </summary>
public sealed record EstimateQuoteRequest
{
    public int? PickupPointId { get; init; }
    public double? PickupLat { get; init; }
    public double? PickupLon { get; init; }
    public int? DropoffPointId { get; init; }
    public double? DropoffLat { get; init; }
    public double? DropoffLon { get; init; }
    public int CategoryId { get; init; }
    public DateTime PickupAt { get; init; }
    public DateTime DropoffAt { get; init; }
    public Guid? UserId { get; init; }
}
