using System.Security.Claims;
using Devora.Services.Authentication;

namespace Devora.Api.Authentication;

/// <summary>Reads the signed-in user from the validated access token.</summary>
public class HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId => GetRequiredId(AccessTokenClaims.UserId);

    public Guid SessionId => GetRequiredId(AccessTokenClaims.SessionId);

    public bool IsInRole(string roleName)
    {
        return GetPrincipal().IsInRole(roleName);
    }

    private Guid GetRequiredId(string claimType)
    {
        var claimValue = GetPrincipal().FindFirst(claimType)?.Value
            ?? throw new InvalidOperationException("There is no signed-in user in this request.");

        return Guid.Parse(claimValue);
    }

    private ClaimsPrincipal GetPrincipal()
    {
        return httpContextAccessor.HttpContext?.User
            ?? throw new InvalidOperationException("The current user is available only during an HTTP request.");
    }
}
