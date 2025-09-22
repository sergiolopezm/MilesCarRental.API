using MediatR;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.GetBarrios;

public sealed class GetBarriosQueryHandler : IRequestHandler<GetBarriosQuery, List<BarrioDto>>
{
    private readonly IBarrioRepository _repo;

    public GetBarriosQueryHandler(IBarrioRepository repo) => _repo = repo;

    public async Task<List<BarrioDto>> Handle(GetBarriosQuery request, CancellationToken cancellationToken)
    {
        var list = await _repo.SearchAsync(request.Query, request.LocalidadId, cancellationToken);
        return list.Select(b => new BarrioDto
        {
            Id = b.Id,
            Codigo = b.Codigo,
            Nombre = b.Nombre,
            LocalidadId = b.LocalidadId,
            LocalidadCodigo = b.Localidad?.Codigo ?? string.Empty,
            LocalidadNombre = b.Localidad?.Nombre ?? string.Empty
        }).ToList();
    }
}