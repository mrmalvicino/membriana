namespace Mvc.Authentication;

public interface ICookieService
{
    public void SetJwtCookie(string token, DateTimeOffset? expires = null);
    public void DeleteJwtCookie();
}
