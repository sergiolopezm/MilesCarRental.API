using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using MilesCarRental.Shared.DTOs.Rental;

namespace MilesCarRental.Application.Rental.Commands.EstimateQuote;

public sealed class EstimateQuoteCommandHandler : IRequestHandler<EstimateQuoteCommand, QuoteDto>
{
    public Task<QuoteDto> Handle(EstimateQuoteCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar en Infrastructure el acceso al SP rental.usp_EstimateQuote
        // y mapear el resultado a QuoteDto.
        throw new NotImplementedException("Estimación de cotización pendiente de implementación en Infrastructure.");
    }
}
