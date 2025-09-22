using Microsoft.OpenApi.Models;

namespace MilesCarRental.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerWithAuth(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "MilesCarRental API", Version = "v1" });
        });
        return services;
    }
}
