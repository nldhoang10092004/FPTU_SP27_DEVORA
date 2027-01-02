using Devora.Data.Entities;
using Devora.Repositories.Accounts;

namespace Devora.Services.Authentication;

public class SessionValidator(
    IUserSessionRepository userSessionRepository,
    IUserRepository userRepository,
    TimeProvider timeProvider) : ISessionValidator
{
    public async Task<bool> IsValidAsync(AccessTokenContent accessToken, CancellationToken cancellationToken)
    {
        var session = await userSessionRepository.FindWithUserAsync(accessToken.SessionId, cancellationToken);

        if (session is null || !IsSessionUsable(session, accessToken))
        {
            return false;
        }

        // A removed role must stop working at once, not when the access token expires.
        // The client then refreshes its tokens and receives the current roles.
        var currentRoleNames = await userRepository.GetRoleNamesAsync(accessToken.UserId, cancellationToken);

        return currentRoleNames.ToHashSet().SetEquals(accessToken.RoleNames);
    }

    private bool IsSessionUsable(UserSession session, AccessTokenContent accessToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        return session.UserId == accessToken.UserId
            && session.RevokedAt is null
            && session.ExpiresAt > now
            && session.SecurityStamp == accessToken.SecurityStamp
            && session.User.SecurityStamp == accessToken.SecurityStamp
            && session.User.Status == UserStatuses.Active;
    }
}
