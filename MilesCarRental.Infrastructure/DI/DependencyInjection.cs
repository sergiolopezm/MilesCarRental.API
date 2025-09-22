using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MilesCarRental.Application.Abstractions;
using MilesCarRental.Infrastructure.External;
using MilesCarRental.Infrastructure.External.Ideca;
using MilesCarRental.Infrastructure.External.Nominatim;
using MilesCarRental.Infrastructure.Persistence;
// using MilesCarRental.Infrastructure.Repositories;
using AutoMapper;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Infrastructure.Repositories;
using MilesCarRental.Domain.Rental.Repositories;
using MilesCarRental.Domain.Auth.Repositories;
using MilesCarRental.Domain.Services;
using MilesCarRental.Infrastructure.Security;

namespace MilesCarRental.Infrastructure.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<DBContext>(options =>
        {
            options.UseSqlServer(connectionString, x => x.UseNetTopologySuite());
        });

        // AutoMapper
        services.AddAutoMapper(typeof(Mapping.MappingProfile).Assembly);

        // Handler para logging automático de APIs externas
        services.AddScoped<ApiLoggingHandler>();

        // Configuración de HttpClients con logging automático para APIs externas
        services.AddHttpClient<INominatimClient, NominatimClient>("NominatimClient", (sp, client) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var baseUrl = configuration["ExternalAPIs:Nominatim:BaseUrl"];
            var timeoutSeconds = configuration.GetValue<int>("ExternalAPIs:Nominatim:TimeoutSeconds", 30);
            var userAgent = configuration["ExternalAPIs:Nominatim:Headers:User-Agent"];
            
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new InvalidOperationException("ExternalAPIs:Nominatim:BaseUrl no configurado en appsettings.");
                
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
            
            if (!string.IsNullOrWhiteSpace(userAgent))
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent);
            }
        })
        .AddHttpMessageHandler<ApiLoggingHandler>();
        
        services.AddHttpClient<IIdecaClient, IdecaClient>("IdecaClient", (sp, client) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var baseUrl = configuration["ExternalAPIs:IDECA:BaseUrl"];
            var timeoutSeconds = configuration.GetValue<int>("ExternalAPIs:IDECA:TimeoutSeconds", 30);
            var userAgent = configuration["ExternalAPIs:IDECA:Headers:User-Agent"];
            
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new InvalidOperationException("ExternalAPIs:IDECA:BaseUrl no configurado en appsettings.");
                
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
            
            if (!string.IsNullOrWhiteSpace(userAgent))
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd(userAgent);
            }
        })
        .AddHttpMessageHandler<ApiLoggingHandler>();

    // Repositorios Domain
    services.AddScoped<ILocalidadRepository, LocalidadRepository>();
    services.AddScoped<IBarrioRepository, BarrioRepository>();
    services.AddScoped<IPointRepository, PointRepository>();
    services.AddScoped<ISpatialCacheRepository, SpatialCacheRepository>();
    services.AddScoped<IVehicleCategoryRepository, VehicleCategoryRepository>();
    services.AddScoped<ILogRepository, LogRepository>();
    
    // Auth
    services.AddScoped<IUsuarioRepository, UsuarioRepository>();
    services.AddSingleton<IPasswordHasher, PasswordHasher>();
    services.AddSingleton<IJwtService, JwtService>();
    
    // Services
    // services.AddScoped<ICustomLoggerFactory, MilesCarRental.Infrastructure.Security.CustomLoggerFactory>();

        return services;
    }
}
