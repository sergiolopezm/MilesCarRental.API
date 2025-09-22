using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MilesCarRental.API.Attributes;

/// <summary>
/// Autoriza peticiones con un JWT válido (placeholder: valida existencia básica del header Authorization).
/// </summary>
public sealed class JwtAuthorizationAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var hasAuth = context.HttpContext.Request.Headers.TryGetValue("Authorization", out var auth) && !string.IsNullOrWhiteSpace(auth);
        if (!hasAuth)
        {
            context.Result = new UnauthorizedResult();
        }
    }
}
