namespace MilesCarRental.API.Middlewares;

public sealed class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    { _next = next; _logger = logger; }

    public async Task Invoke(HttpContext context)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;
        var queryString = context.Request.QueryString.ToString();
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        
        // Log request
        _logger.LogInformation("→ {Method} {Path}{QueryString} desde {IP}", 
            method, path, queryString, ip);
        
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "✗ Error en {Method} {Path}", method, path);
            throw;
        }
        finally
        {
            sw.Stop();
            var statusCode = context.Response.StatusCode;
            var statusIcon = statusCode < 400 ? "✓" : "✗";
            var level = statusCode < 400 ? LogLevel.Information : LogLevel.Warning;
            
            _logger.Log(level, "← {StatusIcon} {Method} {Path} {StatusCode} en {ElapsedMs}ms", 
                statusIcon, method, path, statusCode, sw.ElapsedMilliseconds);
        }
    }
}
