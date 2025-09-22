using MediatR;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.GetBarriosByLocalidad;

public sealed class GetBarriosByLocalidadQueryHandler : IRequestHandler<GetBarriosByLocalidadQuery, List<BarrioDto>>
{
    private readonly IBarrioRepository _barrioRepository;

    public GetBarriosByLocalidadQueryHandler(IBarrioRepository barrioRepository)
    {
        _barrioRepository = barrioRepository;
    }

    public async Task<List<BarrioDto>> Handle(GetBarriosByLocalidadQuery request, CancellationToken cancellationToken)
    {
        var barrios = await _barrioRepository.GetBarriosByLocalidadIdAsync(request.LocalidadId, cancellationToken);

        return barrios.Select(b => new BarrioDto
        {
            Id = b.Id,
            LocalidadId = b.LocalidadId,
            Codigo = b.Codigo,
            Nombre = b.Nombre,
            LocalidadCodigo = b.Localidad?.Codigo ?? string.Empty,
            LocalidadNombre = b.Localidad?.Nombre ?? string.Empty
        }).ToList();
    }
}