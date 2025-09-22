using System;
using FluentValidation;
using MilesCarRental.Application.Rental.Commands.EstimateQuote;

namespace MilesCarRental.Application.Rental.Validators;

public sealed class EstimateQuoteCommandValidator : AbstractValidator<EstimateQuoteCommand>
{
    public EstimateQuoteCommandValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.PickupAt).GreaterThan(DateTime.UtcNow).WithMessage("La fecha de recogida debe ser futura.");
        RuleFor(x => x.DropoffAt).GreaterThan(x => x.PickupAt).WithMessage("La fecha de devolución debe ser posterior a la recogida.");

        When(x => x.PickupPointId == null, () =>
        {
            RuleFor(x => x.PickupLat).NotNull().InclusiveBetween(-90, 90);
            RuleFor(x => x.PickupLon).NotNull().InclusiveBetween(-180, 180);
        });

        When(x => x.DropoffPointId == null, () =>
        {
            RuleFor(x => x.DropoffLat).NotNull().InclusiveBetween(-90, 90);
            RuleFor(x => x.DropoffLon).NotNull().InclusiveBetween(-180, 180);
        });
    }
}
