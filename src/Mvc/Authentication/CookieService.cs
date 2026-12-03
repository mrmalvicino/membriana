namespace Mvc.Authentication;

public class CookieService : ICookieService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly int _expireMinutes;

    public CookieService(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        _expireMinutes = configuration.GetValue<int>("Jwt:ExpireMinutes");
    }

    public void SetJwtCookie(string token, DateTimeOffset? expires = null)
    {
        _httpContextAccessor.HttpContext?.Response.Cookies.Append(
            "jwt",
            token,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = expires ?? DateTimeOffset.UtcNow.AddMinutes(_expireMinutes)
            }
        );
    }

    public void DeleteJwtCookie()
    {
        _httpContextAccessor.HttpContext?.Response.Cookies.Delete("jwt", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/"
        });
    }
}
