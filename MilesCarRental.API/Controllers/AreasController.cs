using MediatR;
using Microsoft.AspNetCore.Mvc;
using MilesCarRental.Application.Geo.Queries.GetLocalidades;
using MilesCarRental.Application.Geo.Queries.GetBarrios;
using MilesCarRental.Application.Geo.Queries.GetBarriosByLocalidad;
using MilesCarRental.Application.Geo.Queries.ResolvePoint;
using MilesCarRental.Application.Geo.Queries.Geocode;
using MilesCarRental.Shared.DTOs.Geo;
using MilesCarRental.Domain.Auth.Repositories;

namespace MilesCarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AreasController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogRepository _logRepository;

    public AreasController(IMediator mediator, ILogRepository logRepository) 
    { 
        _mediator = mediator; 
        _logRepository = logRepository;
    }

    /// <summary>
    /// Buscar localidades por texto
    /// </summary>
    [HttpGet("localidades")]
    [ProducesResponseType(typeof(List<LocalidadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LocalidadDto>>> GetLocalidades([FromQuery] string? query = null)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var accion = $"GET /api/Areas/localidades?query={query}";
        
        try
        {
            await _logRepository.LogAsync("INFO", null, ip, accion, "Iniciando búsqueda de localidades");
            
            var result = await _mediator.Send(new GetLocalidadesQuery(query));
            
            await _logRepository.LogAsync("INFO", null, ip, accion, $"Búsqueda completada. Encontradas {result.Count} localidades");
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            await _logRepository.LogAsync("ERROR", null, ip, accion, $"Error: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Buscar barrios por texto y opcionalmente por localidad
    /// </summary>
    [HttpGet("barrios")]
    [ProducesResponseType(typeof(List<BarrioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BarrioDto>>> GetBarrios([FromQuery] string? query = null, [FromQuery] int? localidadId = null)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var accion = $"GET /api/Areas/barrios?query={query}&localidadId={localidadId}";
        
        try
        {
            await _logRepository.LogAsync("INFO", null, ip, accion, "Iniciando búsqueda de barrios");
            
            var result = await _mediator.Send(new GetBarriosQuery(query, localidadId));
            
            await _logRepository.LogAsync("INFO", null, ip, accion, $"Búsqueda completada. Encontrados {result.Count} barrios");
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            await _logRepository.LogAsync("ERROR", null, ip, accion, $"Error: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Obtener barrios de una localidad específica
    /// </summary>
    [HttpGet("localidades/{localidadId}/barrios")]
    [ProducesResponseType(typeof(List<BarrioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BarrioDto>>> GetBarriosByLocalidad(int localidadId)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var accion = $"GET /api/Areas/localidades/{localidadId}/barrios";
        
        try
        {
            await _logRepository.LogAsync("INFO", null, ip, accion, "Iniciando búsqueda de barrios por localidad");
            
            var result = await _mediator.Send(new GetBarriosByLocalidadQuery(localidadId));
            
            await _logRepository.LogAsync("INFO", null, ip, accion, $"Búsqueda exitosa: {result.Count} barrios encontrados");
            return Ok(result);
        }
        catch (Exception ex)
        {
            await _logRepository.LogAsync("ERROR", null, ip, accion, $"Error: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Resolver punto geográfico a localidad/barrio
    /// </summary>
    [HttpPost("resolve-point")]
    [ProducesResponseType(typeof(LocationAreaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<LocationAreaDto?>> ResolvePoint([FromBody] ResolvePointQuery query)
    {
        var result = await _mediator.Send(query);
        if (result is null) return NoContent();
        return Ok(result);
    }

    /// <summary>
    /// Geocodificar texto a coordenadas usando Nominatim (con cache)
    /// </summary>
    [HttpGet("geocode")]
    [ProducesResponseType(typeof(List<GeocodingResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<GeocodingResultDto>>> Geocode([FromQuery] string q)
    {
        var result = await _mediator.Send(new GeocodeQuery(q));
        return Ok(result);
    }
}
