using System.Net;

namespace Mvc.Exceptions;

public class ApiAuthorizationException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public ApiAuthorizationException(HttpStatusCode statusCode)
        : base("La API rechazó el acceso a la operación solicitada.")
    {
        StatusCode = statusCode;
    }
}
