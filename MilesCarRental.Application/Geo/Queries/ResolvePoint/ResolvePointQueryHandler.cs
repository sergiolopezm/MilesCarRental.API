using MediatR;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Geo.Queries.ResolvePoint;

public sealed class ResolvePointQueryHandler : IRequestHandler<ResolvePointQuery, LocationAreaDto?>
{
    private readonly ILocalidadRepository _localidades;
    private readonly IBarrioRepository _barrios;

    public ResolvePointQueryHandler(ILocalidadRepository localidades, IBarrioRepository barrios)
    { _localidades = localidades; _barrios = barrios; }

    public async Task<LocationAreaDto?> Handle(ResolvePointQuery request, CancellationToken cancellationToken)
    {
        var l = await _localidades.FindByPointAsync(request.Lat, request.Lon, cancellationToken);
        var b = await _barrios.FindByPointAsync(request.Lat, request.Lon, cancellationToken);
        if (l == null && b == null) return null;
        return new LocationAreaDto
        {
            Localidad = l == null ? null : new LocalidadDto { Id = l.Id, Codigo = l.Codigo, Nombre = l.Nombre, CiudadId = l.CiudadId, CiudadNombre = l.Ciudad?.Nombre ?? string.Empty },
            Barrio = b == null ? null : new BarrioDto { Id = b.Id, Codigo = b.Codigo, Nombre = b.Nombre, LocalidadId = b.LocalidadId, LocalidadCodigo = b.Localidad?.Codigo ?? string.Empty, LocalidadNombre = b.Localidad?.Nombre ?? string.Empty }
        };
    }
}