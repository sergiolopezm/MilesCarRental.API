using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MilesCarRental.API.Filters;

public sealed class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;
    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) { _logger = logger; }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "API exception");
        context.Result = new ObjectResult(new { error = context.Exception.Message }) { StatusCode = StatusCodes.Status500InternalServerError };
    }
}
