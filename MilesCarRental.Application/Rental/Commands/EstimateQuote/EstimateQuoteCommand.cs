using System;
using MediatR;
using MilesCarRental.Shared.DTOs.Rental;

namespace MilesCarRental.Application.Rental.Commands.EstimateQuote;

/// <summary>
/// Comando para estimar una cotización de alquiler.
/// </summary>
public sealed record EstimateQuoteCommand : IRequest<QuoteDto>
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
