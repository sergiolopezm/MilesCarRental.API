using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace MilesCarRental.API.Attributes;

public sealed class LogAttribute : ActionFilterAttribute
{
    private readonly ILogger<LogAttribute> _logger;
    private DateTime _start;

    public LogAttribute(ILogger<LogAttribute> logger)
    { _logger = logger; }

    public override void OnActionExecuting(ActionExecutingContext context)
    { _start = DateTime.UtcNow; _logger.LogInformation("{Action} started", context.ActionDescriptor.DisplayName); }

    public override void OnActionExecuted(ActionExecutedContext context)
    { _logger.LogInformation("{Action} finished in {Elapsed} ms", context.ActionDescriptor.DisplayName, (DateTime.UtcNow - _start).TotalMilliseconds); }
}
