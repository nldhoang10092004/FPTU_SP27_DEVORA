namespace Devora.Services.Authentication;

public interface ISessionValidator
{
    /// <summary>
    /// True while an access token can still be trusted: its session is not revoked and not expired, the security
    /// stamp is unchanged, the account is ACTIVE, and the user still has exactly the roles of the token.
    /// </summary>
    Task<bool> IsValidAsync(AccessTokenContent accessToken, CancellationToken cancellationToken);
}
