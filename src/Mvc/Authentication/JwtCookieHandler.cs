using System.Net.Http.Headers;
using System.Net;
using Mvc.Exceptions;

namespace Mvc.Authentication;

public class JwtCookieHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public JwtCookieHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        var context = _httpContextAccessor.HttpContext;

        if (context?.User.Identity?.IsAuthenticated != true)
        {
            throw new ApiAuthorizationException(HttpStatusCode.Unauthorized);
        }

        var token = context.Request.Cookies["jwt"];

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
        {
            var statusCode = response.StatusCode;
            response.Dispose();
            throw new ApiAuthorizationException(statusCode);
        }

        return response;
    }
}
