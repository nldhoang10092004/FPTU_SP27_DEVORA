using Devora.Data.Entities;
using Devora.Repositories.Accounts;
using Devora.Repositories.Common;
using Devora.Services.Audit;

namespace Devora.Services.Authentication;

/// <summary>NS-12: exchanges a refresh token for new tokens and detects reuse of a consumed token.</summary>
public class TokenRefreshService(
    IUserRepository userRepository,
    IUserSessionRepository userSessionRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    ISessionManager sessionManager,
    IAuditWriter auditWriter,
    TimeProvider timeProvider) : ITokenRefreshService
{
    private const string SessionEntityType = "user_sessions";

    public async Task<AuthenticationTokensDto> RefreshAsync(
        string rawRefreshToken,
        ClientInfo clientInfo,
        CancellationToken cancellationToken)
    {
        var tokenHash = RefreshTokenValue.ComputeHash(rawRefreshToken);
        var foundToken = await refreshTokenRepository.FindByHashAsync(tokenHash, cancellationToken)
            ?? throw AuthenticationErrors.InvalidSession();

        // Lock order: user, session, refresh token. The state is checked only after the rows are locked.
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var user = await userRepository.GetForUpdateAsync(foundToken.Session.UserId, cancellationToken)
            ?? throw AuthenticationErrors.InvalidSession();
        var session = await userSessionRepository.GetForUpdateAsync(foundToken.SessionId, cancellationToken)
            ?? throw AuthenticationErrors.InvalidSession();
        var refreshToken = await refreshTokenRepository.GetForUpdateAsync(foundToken.Id, cancellationToken)
            ?? throw AuthenticationErrors.InvalidSession();

        if (refreshToken.ConsumedAt is not null)
        {
            await HandleTokenReuseAsync(session, clientInfo, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            throw AuthenticationErrors.InvalidSession();
        }

        EnsureCanRefresh(user, session, refreshToken);

        var tokens = await sessionManager.RotateRefreshTokenAsync(session, refreshToken, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return tokens;
    }

    // A consumed token can come back only if it was copied, so the whole session is no longer trusted.
    private async Task HandleTokenReuseAsync(
        UserSession session,
        ClientInfo clientInfo,
        CancellationToken cancellationToken)
    {
        if (session.RevokedAt is not null)
        {
            return;
        }

        await sessionManager.RevokeSessionAsync(session, SessionRevokeReasons.TokenReuse, cancellationToken);
        auditWriter.Write(new AuditEntry
        {
            Action = AuthenticationAuditActions.RefreshTokenReused,
            EntityType = SessionEntityType,
            EntityId = session.Id.ToString(),
            ActorRole = AuditActorRoles.System,
            IpAddress = clientInfo.IpAddress,
            Data = new { session.UserId }
        });
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void EnsureCanRefresh(User user, UserSession session, RefreshToken refreshToken)
    {
        if (user.Status != UserStatuses.Active)
        {
            throw AuthenticationErrors.AccountUnavailable();
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var isSessionUsable = session.RevokedAt is null
            && session.ExpiresAt > now
            && session.SecurityStamp == user.SecurityStamp;
        var isTokenUsable = refreshToken.RevokedAt is null
            && refreshToken.ExpiresAt > now;

        if (!isSessionUsable || !isTokenUsable)
        {
            throw AuthenticationErrors.InvalidSession();
        }
    }
}
