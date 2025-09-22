using MilesCarRental.API.Middlewares;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MilesCarRental.API.Extensions;

public static class AppExtensions
{
    public static IServiceCollection AddApiBasics(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        services.AddCors(options =>
        {
            if (origins.Length > 0)
            {
                options.AddDefaultPolicy(policy =>
                    policy.WithOrigins(origins)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials());
            }
            else
            {
                options.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
            }
        });
        services.AddHealthChecks();
        return services;
    }

    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.UseHttpsRedirection();
        app.UseRouting();
    // Autenticación (si está configurada en Program)
    app.UseAuthentication();
    // CORS (usa la política por defecto configurada)
    app.UseCors();
        app.UseMiddleware<LoggingMiddleware>();
        app.UseMiddleware<ErrorHandlingMiddleware>();
        app.UseAuthorization();
        app.MapHealthChecks("/health");
        return app;
    }
}
