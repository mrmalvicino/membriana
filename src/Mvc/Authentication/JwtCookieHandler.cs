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
		HttpContext? context = _httpContextAccessor.HttpContext;

		if (context?.User.Identity?.IsAuthenticated != true)
		{
			throw new ApiAuthorizationException(HttpStatusCode.Unauthorized);
		}

		string? token = context.Request.Cookies["jwt"];

		if (!string.IsNullOrWhiteSpace(token))
		{
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
		}

		HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

		if (response.StatusCode == HttpStatusCode.Unauthorized ||
			response.StatusCode == HttpStatusCode.Forbidden)
		{
			HttpStatusCode statusCode = response.StatusCode;
			response.Dispose();
			throw new ApiAuthorizationException(statusCode);
		}

		return response;
	}
}
