using MediatR;
using MilesCarRental.Domain.Geo.Repositories;

namespace MilesCarRental.Application.Rental.Queries.GetNearestPoints;

public sealed class GetNearestPointsQueryHandler : IRequestHandler<GetNearestPointsQuery, NearestPointsResult>
{
    private readonly IPointRepository _pointRepository;
    private readonly ILocalidadRepository _localidadRepository;
    private readonly IBarrioRepository _barrioRepository;

    public GetNearestPointsQueryHandler(
        IPointRepository pointRepository,
        ILocalidadRepository localidadRepository,
        IBarrioRepository barrioRepository)
    {
        _pointRepository = pointRepository;
        _localidadRepository = localidadRepository;
        _barrioRepository = barrioRepository;
    }

    public async Task<NearestPointsResult> Handle(GetNearestPointsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Obtener información de la localidad
            var localidad = await _localidadRepository.GetByIdAsync(request.LocalidadId, cancellationToken);

            if (localidad == null)
            {
                return new NearestPointsResult
                {
                    LocalidadId = request.LocalidadId,
                    LocalidadNombre = "Localidad no encontrada",
                    Mensaje = "La localidad especificada no existe."
                };
            }

            var result = new NearestPointsResult
            {
                LocalidadId = request.LocalidadId,
                LocalidadNombre = localidad.Nombre,
                BarrioId = request.BarrioId
            };

            // Si se especifica un barrio, buscar información del barrio
            if (request.BarrioId.HasValue)
            {
                var barrio = await _barrioRepository.GetByIdAsync(request.BarrioId.Value, cancellationToken);

                if (barrio == null || barrio.LocalidadId != request.LocalidadId)
                {
                    result.Mensaje = "El barrio especificado no existe en esta localidad.";
                    return result;
                }

                result.BarrioNombre = barrio.Nombre;

                // Buscar puntos dentro del barrio específico
                var puntosEnBarrio = await _pointRepository.GetByAreaAsync(
                    localidadId: request.LocalidadId, 
                    barrioId: request.BarrioId, 
                    typeId: null, 
                    ct: cancellationToken);

                var puntosEnBarrioDto = puntosEnBarrio.Select(p => new PointInfo
                {
                    PointId = p.Id,
                    Nombre = p.Nombre,
                    Direccion = p.Address ?? "Dirección no disponible",
                    Latitud = p.Lat ?? 0,
                    Longitud = p.Lon ?? 0,
                    LocalidadId = p.LocalidadId,
                    LocalidadNombre = p.Localidad?.Nombre,
                    BarrioId = p.BarrioId,
                    BarrioNombre = p.Barrio?.Nombre,
                    PointType = p.PointType?.Name ?? "Desconocido"
                }).ToList();

                result.PuntosEnBarrio = puntosEnBarrioDto;
                result.BarrioHasPuntos = puntosEnBarrioDto.Any();

                if (result.BarrioHasPuntos)
                {
                    result.Mensaje = $"Encontrados {puntosEnBarrioDto.Count} puntos de servicio en {barrio.Nombre}.";
                }
                else
                {
                    // Buscar puntos cercanos en la misma localidad
                    var puntosCercanos = await _pointRepository.GetByAreaAsync(
                        localidadId: request.LocalidadId, 
                        barrioId: null, 
                        typeId: null, 
                        ct: cancellationToken);

                    var puntosCercanosDto = puntosCercanos.Take(10).Select(p => new PointInfo
                    {
                        PointId = p.Id,
                        Nombre = p.Nombre,
                        Direccion = p.Address ?? "Dirección no disponible",
                        Latitud = p.Lat ?? 0,
                        Longitud = p.Lon ?? 0,
                        LocalidadId = p.LocalidadId,
                        LocalidadNombre = p.Localidad?.Nombre,
                        BarrioId = p.BarrioId,
                        BarrioNombre = p.Barrio?.Nombre,
                        PointType = p.PointType?.Name ?? "Desconocido"
                    }).ToList();

                    result.PuntosCercanos = puntosCercanosDto;
                    result.Mensaje = $"No hay puntos de servicio directamente en {barrio.Nombre}. " +
                                    $"Encontrados {puntosCercanosDto.Count} puntos cercanos en {localidad.Nombre}.";
                }
            }
            else
            {
                // Si no se especifica barrio, mostrar todos los puntos de la localidad
                var todosLosPuntos = await _pointRepository.GetByAreaAsync(
                    localidadId: request.LocalidadId, 
                    barrioId: null, 
                    typeId: null, 
                    ct: cancellationToken);

                var todosLosPuntosDto = todosLosPuntos.Take(20).Select(p => new PointInfo
                {
                    PointId = p.Id,
                    Nombre = p.Nombre,
                    Direccion = p.Address ?? "Dirección no disponible",
                    Latitud = p.Lat ?? 0,
                    Longitud = p.Lon ?? 0,
                    LocalidadId = p.LocalidadId,
                    LocalidadNombre = p.Localidad?.Nombre,
                    BarrioId = p.BarrioId,
                    BarrioNombre = p.Barrio?.Nombre,
                    PointType = p.PointType?.Name ?? "Desconocido"
                }).ToList();

                result.PuntosCercanos = todosLosPuntosDto;
                result.Mensaje = $"Encontrados {todosLosPuntosDto.Count} puntos de servicio en {localidad.Nombre}.";
            }

            return result;
        }
        catch (Exception ex)
        {
            // Log the error (you can inject ILogger if needed)
            return new NearestPointsResult
            {
                LocalidadId = request.LocalidadId,
                LocalidadNombre = "Error",
                Mensaje = $"Error al buscar puntos de servicio: {ex.Message}"
            };
        }
    }
}