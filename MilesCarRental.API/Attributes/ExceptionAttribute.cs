using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace MilesCarRental.API.Attributes;

public sealed class ExceptionAttribute : ExceptionFilterAttribute
{
    private readonly ILogger<ExceptionAttribute> _logger;
    public ExceptionAttribute(ILogger<ExceptionAttribute> logger) { _logger = logger; }

    public override void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Unhandled exception at {Action}", context.ActionDescriptor.DisplayName);
        context.Result = new ObjectResult(new { error = "Internal Server Error" }) { StatusCode = StatusCodes.Status500InternalServerError };
    }
}
