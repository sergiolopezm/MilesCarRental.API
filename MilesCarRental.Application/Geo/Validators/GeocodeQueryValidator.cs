using FluentValidation;
using MilesCarRental.Application.Geo.Queries.Geocode;

namespace MilesCarRental.Application.Geo.Validators;

public sealed class GeocodeQueryValidator : AbstractValidator<GeocodeQuery>
{
    public GeocodeQueryValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty().WithMessage("La consulta no puede estar vacía.")
            .MinimumLength(3).WithMessage("La consulta debe tener al menos 3 caracteres.");
    }
}
