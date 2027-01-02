using Devora.Data.Entities;

namespace Devora.Services.Authentication;

/// <summary>
/// Creates, renews and revokes sessions. The caller opens the transaction, locks the user row first,
/// and saves and commits afterwards.
/// </summary>
public interface ISessionManager
{
    Task<AuthenticationTokensDto> StartSessionAsync(
        User user,
        string clientType,
        string? deviceName,
        ClientInfo clientInfo,
        CancellationToken cancellationToken);

    /// <summary>Uses up the current refresh token and issues new tokens for the same session.</summary>
    Task<AuthenticationTokensDto> RotateRefreshTokenAsync(
        UserSession session,
        RefreshToken currentToken,
        CancellationToken cancellationToken);

    /// <param name="session">A session row that the caller has locked.</param>
    /// <param name="revokeReason">One of <see cref="SessionRevokeReasons"/>.</param>
    Task RevokeSessionAsync(UserSession session, string revokeReason, CancellationToken cancellationToken);

    /// <summary>Changes the security stamp and revokes every session, so that all access tokens stop working.</summary>
    Task RevokeAllSessionsAsync(User user, string revokeReason, CancellationToken cancellationToken);
}
