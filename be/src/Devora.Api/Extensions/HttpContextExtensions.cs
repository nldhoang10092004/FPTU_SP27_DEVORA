using Devora.Services.Authentication;

namespace Devora.Api.Extensions;

public static class HttpContextExtensions
{
    public static ClientInfo GetClientInfo(this HttpContext httpContext)
    {
        var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = httpContext.Request.Headers.UserAgent.ToString();

        return new ClientInfo(ipAddress, userAgent);
    }
}
