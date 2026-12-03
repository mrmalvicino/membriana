using Microsoft.AspNetCore.Authentication;
using Mvc.Exceptions;
using System.Net;
using System.Security.Claims;

namespace Mvc.Authentication;

public class ApiAuthorizationMiddleware
{
    private readonly RequestDelegate _next;

    public ApiAuthorizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ICookieService cookieService)
    {
        try
        {
            await _next(context);
        }
        catch (ApiAuthorizationException exception) when (!context.Response.HasStarted)
        {
            context.Response.Clear();

            if (exception.StatusCode == HttpStatusCode.Unauthorized)
            {
                cookieService.DeleteJwtCookie();
                context.User = new ClaimsPrincipal(new ClaimsIdentity());
                await context.ChallengeAsync();
            }
            else
            {
                await context.ForbidAsync();
            }
        }
    }
}
