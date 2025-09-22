using MediatR;
using Microsoft.AspNetCore.Mvc;
using MilesCarRental.Application.Rental.Queries.GetPoints;
using MilesCarRental.Application.Rental.Queries.GetVehicleCategories;
using MilesCarRental.Shared.DTOs.Geo;
using MilesCarRental.Shared.DTOs.Rental;
using MilesCarRental.Shared.Enums;

namespace MilesCarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RentalController : ControllerBase
{
    private readonly IMediator _mediator;
    public RentalController(IMediator mediator) { _mediator = mediator; }

    /// <summary>
    /// Obtener categorías de vehículos disponibles
    /// </summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(List<VehicleCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<VehicleCategoryDto>>> GetCategories()
    {
        var result = await _mediator.Send(new GetVehicleCategoriesQuery());
        return Ok(result);
    }

    /// <summary>
    /// Buscar puntos de recogida/devolución por área o cercanía
    /// </summary>
    [HttpGet("points")]
    [ProducesResponseType(typeof(List<PointDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PointDto>>> GetPoints(
        [FromQuery] int? localidadId,
        [FromQuery] int? barrioId,
        [FromQuery] double? nearLat,
        [FromQuery] double? nearLon,
        [FromQuery] int radiusMeters = 2000,
        [FromQuery] PointType? pointType = null)
    {
        var result = await _mediator.Send(new GetPointsQuery(localidadId, barrioId, nearLat, nearLon, radiusMeters, pointType));
        return Ok(result);
    }
}
