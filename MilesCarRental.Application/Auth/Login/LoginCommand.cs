using MediatR;
using MilesCarRental.Shared.DTOs.Auth;

namespace MilesCarRental.Application.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;
