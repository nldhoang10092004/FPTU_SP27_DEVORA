namespace Devora.Services.Authentication;

/// <summary>Names of the claims in the access token.</summary>
public static class AccessTokenClaims
{
    public const string UserId = "sub";
    public const string SessionId = "sid";
    public const string SecurityStamp = "stamp";
    public const string Role = "role";
}
