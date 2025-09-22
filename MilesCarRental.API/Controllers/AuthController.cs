using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MilesCarRental.Application.Auth.Login;
using MilesCarRental.Shared.DTOs.Auth;

namespace MilesCarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuthController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Autentica al usuario con email y contraseña y devuelve un JWT.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] UsuarioLoginDto dto, CancellationToken ct)
    {
        var cmd = new LoginCommand(dto.Email, dto.Password);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}
