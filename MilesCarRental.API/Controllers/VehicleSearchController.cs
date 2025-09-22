using Microsoft.AspNetCore.Mvc;
using MilesCarRental.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MediatR;
using MilesCarRental.Application.Rental.Queries.GetVehiclesByLocalidad;
using MilesCarRental.Application.Rental.Queries.GetNearestPoints;

namespace MilesCarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehicleSearchController : ControllerBase
{
    private readonly DBContext _db;
    private readonly ILogger<VehicleSearchController> _logger;
    private readonly IMediator _mediator;

    public VehicleSearchController(DBContext db, ILogger<VehicleSearchController> logger, IMediator mediator)
    {
        _db = db;
        _logger = logger;
        _mediator = mediator;
    }

    /// <summary>
    /// Busca vehículos disponibles por localidad
    /// GET /api/VehicleSearch/byLocalidad/16
    /// </summary>
    [HttpGet("byLocalidad/{localidadId}")]
    public async Task<IActionResult> GetVehiclesByLocalidad(int localidadId, CancellationToken ct = default)
    {
        try
        {
            // Obtener información de la localidad
            var localidad = await _db.Localidads.FirstOrDefaultAsync(l => l.Id == localidadId, ct);
            if (localidad == null)
            {
                return NotFound(new { message = "Localidad no encontrada", localidadId });
            }

            // Buscar sucursales en esa localidad
            var sucursales = await _db.Branches
                .Where(b => b.LocalidadId == localidadId && b.IsActive)
                .ToListAsync(ct);

            if (!sucursales.Any())
            {
                return Ok(new
                {
                    localidad = new { localidad.Id, localidad.Nombre },
                    vehiculosDisponibles = 0,
                    mensaje = "No hay puntos de alquiler disponibles en esta localidad",
                    sucursales = new List<object>()
                });
            }

            // Obtener inventario total por categoría
            var inventario = await _db.FleetStocks
                .Where(fs => sucursales.Select(s => s.Id).Contains(fs.BranchId))
                .Include(fs => fs.Category)
                .GroupBy(fs => new { fs.CategoryId, fs.Category.Name })
                .Select(g => new
                {
                    categoriaId = g.Key.CategoryId,
                    categoriaNombre = g.Key.Name,
                    vehiculosDisponibles = g.Sum(fs => fs.Quantity)
                })
                .ToListAsync(ct);

            var totalVehiculos = inventario.Sum(i => i.vehiculosDisponibles);

            var response = new
            {
                localidad = new { localidad.Id, localidad.Nombre },
                vehiculosDisponibles = totalVehiculos,
                categorias = inventario,
                sucursales = sucursales.Select(s => new
                {
                    s.Id,
                    s.Nombre,
                    coordenadas = s.Location != null ? new
                    {
                        lat = s.Location.Coordinate?.Y,
                        lng = s.Location.Coordinate?.X
                    } : null
                }).ToList()
            };

            _logger.LogInformation("🚗 Búsqueda de vehículos en {LocalidadNombre}: {TotalVehiculos} vehículos disponibles", 
                localidad.Nombre, totalVehiculos);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error buscando vehículos en localidad {LocalidadId}", localidadId);
            return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
        }
    }

    /// <summary>
    /// Busca puntos de alquiler por barrio dentro de una localidad
    /// GET /api/VehicleSearch/puntosPorBarrio/16?barrioQuery=portal
    /// </summary>
    [HttpGet("puntosPorBarrio/{localidadId}")]
    public async Task<IActionResult> GetPuntosPorBarrio(int localidadId, [FromQuery] string? barrioQuery = null, CancellationToken ct = default)
    {
        try
        {
            var localidad = await _db.Localidads.FirstOrDefaultAsync(l => l.Id == localidadId, ct);
            if (localidad == null)
            {
                return NotFound(new { message = "Localidad no encontrada", localidadId });
            }

            // Buscar barrios en la localidad
            var barrios = await _db.Barrios
                .Where(b => b.LocalidadId == localidadId && b.Activo)
                .Where(b => string.IsNullOrEmpty(barrioQuery) || b.Nombre.Contains(barrioQuery))
                .Take(10)
                .ToListAsync(ct);

            // Buscar sucursales en la localidad
            var sucursalesEnLocalidad = await _db.Branches
                .Where(b => b.LocalidadId == localidadId && b.IsActive)
                .ToListAsync(ct);

            var response = new
            {
                localidad = new { localidad.Id, localidad.Nombre },
                barriosBuscados = barrios.Select(b => new { b.Id, b.Nombre }).Take(5),
                puntosDisponibles = sucursalesEnLocalidad.Select(s => new
                {
                    sucursalId = s.Id,
                    nombre = s.Nombre,
                    direccion = "Punto de alquiler en " + localidad.Nombre,
                    coordenadas = s.Location != null ? new
                    {
                        lat = s.Location.Coordinate?.Y,
                        lng = s.Location.Coordinate?.X
                    } : null,
                    esExacto = false, // No tenemos la relación exacta barrio-sucursal aún
                    distanciaAproximada = "< 5 km" // Valor estimado
                }),
                recomendacion = sucursalesEnLocalidad.Any() 
                    ? $"Encontramos {sucursalesEnLocalidad.Count} punto(s) de alquiler en {localidad.Nombre}. Recomendamos el más cercano a tu ubicación."
                    : "No hay puntos de alquiler disponibles en esta localidad."
            };

            _logger.LogInformation("📍 Búsqueda de puntos en {LocalidadNombre} con barrio '{BarrioQuery}': {PuntosEncontrados} puntos", 
                localidad.Nombre, barrioQuery ?? "todos", sucursalesEnLocalidad.Count);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error buscando puntos en localidad {LocalidadId} con barrio {BarrioQuery}", localidadId, barrioQuery);
            return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
        }
    }

    /// <summary>
    /// Endpoint combinado que implementa el flujo completo
    /// GET /api/VehicleSearch/flow?localidad=bosa&barrio=portal
    /// </summary>
    [HttpGet("flow")]
    public async Task<IActionResult> FlowCompleto([FromQuery] string? localidad = null, [FromQuery] string? barrio = null, CancellationToken ct = default)
    {
        try
        {
            // Si no hay localidad, mostrar localidades disponibles
            if (string.IsNullOrEmpty(localidad))
            {
                var localidades = await _db.Localidads
                    .Where(l => l.Activo)
                    .Join(_db.Branches, l => l.Id, b => b.LocalidadId, (l, b) => l)
                    .Distinct()
                    .Select(l => new { l.Id, l.Nombre })
                    .ToListAsync(ct);

                return Ok(new
                {
                    paso = 1,
                    titulo = "Selecciona tu localidad de recogida",
                    localidadesDisponibles = localidades
                });
            }

            // Buscar localidad por nombre
            var localidadEncontrada = await _db.Localidads
                .FirstOrDefaultAsync(l => l.Activo && l.Nombre.Contains(localidad), ct);

            if (localidadEncontrada == null)
            {
                return NotFound(new { message = "Localidad no encontrada", localidadBuscada = localidad });
            }

            // Obtener inventario de la localidad
            var vehiculosInfo = await GetVehiclesByLocalidad(localidadEncontrada.Id, ct);
            
            // Si no hay barrio especificado, mostrar info de vehículos y pedir barrio
            if (string.IsNullOrEmpty(barrio))
            {
                var puntosInfo = await GetPuntosPorBarrio(localidadEncontrada.Id, null, ct);
                
                return Ok(new
                {
                    paso = 2,
                    titulo = $"Vehículos disponibles en {localidadEncontrada.Nombre}",
                    vehiculos = ((OkObjectResult)vehiculosInfo).Value,
                    siguientePaso = "Especifica el barrio para encontrar el punto más cercano",
                    ejemplos = new[] { "brasil", "portal", "tintal", "san bernardino" }
                });
            }

            // Flujo completo con barrio
            var puntosConBarrio = await GetPuntosPorBarrio(localidadEncontrada.Id, barrio, ct);
            
            return Ok(new
            {
                paso = 3,
                titulo = $"Resultado de búsqueda en {localidadEncontrada.Nombre}",
                barrioBuscado = barrio,
                vehiculos = ((OkObjectResult)vehiculosInfo).Value,
                puntos = ((OkObjectResult)puntosConBarrio).Value,
                mensaje = "¡Proceso completado! Selecciona un punto y procede con tu reserva."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error en flujo completo con localidad {Localidad} y barrio {Barrio}", localidad, barrio);
            return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
        }
    }

    /// <summary>
    /// Nuevo endpoint: Obtener disponibilidad de vehículos por localidad
    /// GET /api/VehicleSearch/disponibilidad/{localidadId}
    /// </summary>
    [HttpGet("disponibilidad/{localidadId}")]
    public async Task<IActionResult> GetDisponibilidadVehiculos(int localidadId, CancellationToken ct = default)
    {
        try
        {
            var result = await _mediator.Send(new GetVehiclesByLocalidadQuery(localidadId), ct);
            
            _logger.LogInformation("🚗 Consulta de disponibilidad en localidad {LocalidadId}: {TotalVehiculos} vehículos", 
                localidadId, result.TotalVehiculos);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error obteniendo disponibilidad en localidad {LocalidadId}", localidadId);
            return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
        }
    }

    /// <summary>
    /// Nuevo endpoint: Buscar puntos más cercanos por barrio
    /// GET /api/VehicleSearch/puntos-cercanos/{localidadId}?barrioId=123
    /// </summary>
    [HttpGet("puntos-cercanos/{localidadId}")]
    public async Task<IActionResult> GetPuntosCercanos(int localidadId, [FromQuery] int? barrioId = null, CancellationToken ct = default)
    {
        try
        {
            var result = await _mediator.Send(new GetNearestPointsQuery(localidadId, barrioId), ct);
            
            _logger.LogInformation("📍 Búsqueda de puntos cercanos en localidad {LocalidadId}, barrio {BarrioId}", 
                localidadId, barrioId);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error buscando puntos cercanos en localidad {LocalidadId}, barrio {BarrioId}", 
                localidadId, barrioId);
            return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
        }
    }

    /// <summary>
    /// Endpoint principal para el flujo de búsqueda de vehículos
    /// GET /api/VehicleSearch/busqueda-completa/{localidadId}?barrioId=123
    /// </summary>
    [HttpGet("busqueda-completa/{localidadId}")]
    public async Task<IActionResult> BusquedaCompleta(int localidadId, [FromQuery] int? barrioId = null, CancellationToken ct = default)
    {
        try
        {
            // Obtener disponibilidad de vehículos
            var vehiculos = await _mediator.Send(new GetVehiclesByLocalidadQuery(localidadId), ct);
            
            // Obtener puntos cercanos
            var puntos = await _mediator.Send(new GetNearestPointsQuery(localidadId, barrioId), ct);

            var response = new
            {
                vehiculos,
                puntos,
                resumen = new
                {
                    totalVehiculos = vehiculos.TotalVehiculos,
                    sucursalesDisponibles = vehiculos.Sucursales.Count,
                    barrioEspecificado = barrioId.HasValue,
                    puntosEnBarrio = puntos.PuntosEnBarrio.Count,
                    puntosCercanos = puntos.PuntosCercanos.Count,
                    mensaje = DeterminarMensajeResumen(vehiculos, puntos)
                }
            };

            _logger.LogInformation("🔍 Búsqueda completa - Localidad: {LocalidadId}, Barrio: {BarrioId}, Vehículos: {TotalVehiculos}", 
                localidadId, barrioId, vehiculos.TotalVehiculos);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error en búsqueda completa - Localidad: {LocalidadId}, Barrio: {BarrioId}", 
                localidadId, barrioId);
            return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
        }
    }

    private static string DeterminarMensajeResumen(VehicleAvailabilityResult vehiculos, NearestPointsResult puntos)
    {
        if (vehiculos.TotalVehiculos == 0)
        {
            return "No hay vehículos disponibles en esta localidad actualmente.";
        }

        if (puntos.BarrioHasPuntos)
        {
            return $"¡Excelente! Tenemos {vehiculos.TotalVehiculos} vehículos disponibles y {puntos.PuntosEnBarrio.Count} puntos de servicio en tu barrio.";
        }

        if (puntos.PuntosCercanos.Any())
        {
            return $"Tenemos {vehiculos.TotalVehiculos} vehículos disponibles. El punto más cercano está en {puntos.PuntosCercanos.FirstOrDefault()?.BarrioNombre ?? "un barrio cercano"}.";
        }

        return $"Tenemos {vehiculos.TotalVehiculos} vehículos disponibles en {vehiculos.LocalidadNombre}, pero no hay puntos de servicio configurados aún.";
    }
}