using Devora.Repositories.Accounts;

namespace Devora.Services.Authentication;

public class SessionValidator(IUserSessionRepository userSessionRepository, TimeProvider timeProvider) : ISessionValidator
{
    public async Task<bool> IsValidAsync(
        Guid userId,
        Guid sessionId,
        Guid securityStamp,
        CancellationToken cancellationToken)
    {
        var session = await userSessionRepository.FindWithUserAsync(sessionId, cancellationToken);

        if (session is null || session.UserId != userId)
        {
            return false;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;

        return session.RevokedAt is null
            && session.ExpiresAt > now
            && session.SecurityStamp == securityStamp
            && session.User.SecurityStamp == securityStamp
            && session.User.Status == UserStatuses.Active;
    }
}
