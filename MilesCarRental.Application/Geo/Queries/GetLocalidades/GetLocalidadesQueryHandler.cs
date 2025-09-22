using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.GetLocalidades;

public sealed class GetLocalidadesQueryHandler : IRequestHandler<GetLocalidadesQuery, List<LocalidadDto>>
{
    private readonly ILocalidadRepository _repo;

    public GetLocalidadesQueryHandler(ILocalidadRepository repo) => _repo = repo;

    public async Task<List<LocalidadDto>> Handle(GetLocalidadesQuery request, CancellationToken cancellationToken)
    {
        var list = await _repo.SearchAsync(request.Query, cancellationToken);
        return list.Select(l => new LocalidadDto
        {
            Id = l.Id,
            Codigo = l.Codigo,
            Nombre = l.Nombre,
            CiudadId = l.CiudadId,
            CiudadNombre = l.Ciudad?.Nombre ?? string.Empty
        }).ToList();
    }
}
