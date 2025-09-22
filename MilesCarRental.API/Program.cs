using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MilesCarRental.Application;
using MilesCarRental.Background;
using MilesCarRental.API.Extensions;
using MilesCarRental.Infrastructure.DI;
using Serilog;

// Configurar Serilog desde configuración
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .Build())
    .CreateLogger();

try
{
    Log.Information("Iniciando Miles Car Rental API");

    var builder = WebApplication.CreateBuilder(args);

    // Usar Serilog
    builder.Host.UseSerilog();

    // Add services to the container.

    builder.Services.AddControllers();
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddBackground();
    builder.Services.AddApiBasics(builder.Configuration);
    builder.Services.AddSwaggerWithAuth();

    // Configurar CORS para el frontend Blazor
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("BlazorFrontend", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    // JWT Authentication (si JwtSettings está configurado)
    var jwtSection = builder.Configuration.GetSection("JwtSettings");
    var jwtKey = jwtSection["Key"];
    if (!string.IsNullOrWhiteSpace(jwtKey))
    {
        var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey));
        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = !string.IsNullOrEmpty(jwtSection["Issuer"]),
                ValidIssuer = jwtSection["Issuer"],
                ValidateAudience = !string.IsNullOrEmpty(jwtSection["Audience"]),
                ValidAudience = jwtSection["Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });
    }

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    app.UseCors("BlazorFrontend");
    app.UseApiPipeline();
    app.UseAuthentication();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación falló al iniciar");
}
finally
{
    Log.CloseAndFlush();
}
