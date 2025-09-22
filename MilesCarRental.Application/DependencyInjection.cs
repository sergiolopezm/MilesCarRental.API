using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MilesCarRental.Application.Behaviors;

namespace MilesCarRental.Application;

/// <summary>
/// Configuración de inyección de dependencias para la capa Application.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra MediatR, FluentValidation y comportamientos de pipeline.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
