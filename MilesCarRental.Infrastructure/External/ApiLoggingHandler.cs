using System.Diagnostics;
using Microsoft.Extensions.Logging;
using MilesCarRental.Infrastructure.Persistence;

namespace MilesCarRental.Infrastructure.External;

/// <summary>
/// Handler para logging automático de llamadas a APIs externas en cache.ApiRequestLog
/// </summary>
public sealed class ApiLoggingHandler : DelegatingHandler
{
    private readonly DBContext _dbContext;
    private readonly ILogger<ApiLoggingHandler> _logger;

    public ApiLoggingHandler(DBContext dbContext, ILogger<ApiLoggingHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var requestedAt = DateTime.UtcNow;
        var stopwatch = Stopwatch.StartNew();
        var requestUrl = request.RequestUri?.ToString() ?? "Unknown";
        
        HttpResponseMessage? response = null;
        Exception? exception = null;
        
        try
        {
            _logger.LogInformation("🌐 Enviando request a API externa: {Url}", requestUrl);
            
            response = await base.SendAsync(request, cancellationToken);
            
            stopwatch.Stop();
            
            // Inspeccionar contenido para detectar errores de ArcGIS/IDECA
            int actualStatusCode = (int)response.StatusCode;
            string? errorDetails = null;
            
            if (response.IsSuccessStatusCode && requestUrl.Contains("arcgis"))
            {
                try
                {
                    var content = await response.Content.ReadAsStringAsync(cancellationToken);
                    if (content.Contains("\"error\"") && content.Contains("\"code\""))
                    {
                        // Es una respuesta de error de ArcGIS disfrazada como 200
                        var errorStart = content.IndexOf("\"code\":");
                        if (errorStart > 0)
                        {
                            var errorEnd = content.IndexOf("}", errorStart);
                            if (errorEnd > errorStart)
                            {
                                errorDetails = content.Substring(errorStart, errorEnd - errorStart);
                                actualStatusCode = 400; // Marcar como error real
                            }
                        }
                    }
                }
                catch
                {
                    // Si no se puede leer el contenido, mantener el status original
                }
            }
            
            if (actualStatusCode >= 400)
            {
                _logger.LogWarning("⚠️ API externa retornó error: {StatusCode} en {ElapsedMs}ms - {Url} - {Error}", 
                    actualStatusCode, stopwatch.ElapsedMilliseconds, requestUrl, errorDetails ?? "Sin detalles");
            }
            else
            {
                _logger.LogInformation("✅ Response de API externa: {StatusCode} en {ElapsedMs}ms - {Url}", 
                    actualStatusCode, stopwatch.ElapsedMilliseconds, requestUrl);
            }
            
            // Registrar en cache.ApiRequestLog con el status code real
            await LogApiRequestAsync(requestUrl, requestedAt, stopwatch.ElapsedMilliseconds, actualStatusCode, errorDetails, cancellationToken);
            
            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            exception = ex;
            
            _logger.LogError(ex, "❌ Error en API externa después de {ElapsedMs}ms - {Url}", 
                stopwatch.ElapsedMilliseconds, requestUrl);
            
            // Registrar error en cache.ApiRequestLog
            await LogApiRequestAsync(requestUrl, requestedAt, stopwatch.ElapsedMilliseconds, null, ex.Message, cancellationToken);
            
            throw;
        }
    }

    private async Task LogApiRequestAsync(string requestUrl, DateTime requestedAt, long responseTimeMs, int? statusCode, string? errorMessage, CancellationToken cancellationToken)
    {
        try
        {
            // Determinar EndpointId basado en la URL
            var endpointId = GetEndpointId(requestUrl);
            
            var logEntry = new ApiRequestLog
            {
                EndpointId = endpointId,
                RequestUrl = requestUrl,
                RequestedAt = requestedAt,
                ResponseTimeMs = (int)responseTimeMs,
                StatusCode = statusCode,
                ErrorMessage = errorMessage
            };

            _dbContext.ApiRequestLogs.Add(logEntry);
            await _dbContext.SaveChangesAsync(cancellationToken);
            
            _logger.LogDebug("📝 Guardado log de API en cache.ApiRequestLog: {Url}", requestUrl);
        }
        catch (Exception ex)
        {
            // No lanzar excepción para evitar fallos en la aplicación por logging
            _logger.LogError(ex, "❌ Error guardando log de API externa: {Url}", requestUrl);
        }
    }

    private static int GetEndpointId(string requestUrl)
    {
        // Mapear URLs a EndpointIds específicos
        if (requestUrl.Contains("ideca.gov.co") || requestUrl.Contains("arcgis"))
        {
            return 1; // IDECA API
        }
        
        if (requestUrl.Contains("nominatim"))
        {
            return 2; // Nominatim API
        }
        
        return 999; // API externa desconocida
    }
}