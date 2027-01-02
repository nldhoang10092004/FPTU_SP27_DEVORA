namespace Devora.Services.Authentication;

public interface ISessionValidator
{
    /// <summary>
    /// True while the session of an access token still works: not revoked, not expired,
    /// same security stamp, and the account is ACTIVE.
    /// </summary>
    Task<bool> IsValidAsync(
        Guid userId,
        Guid sessionId,
        Guid securityStamp,
        CancellationToken cancellationToken);
}
