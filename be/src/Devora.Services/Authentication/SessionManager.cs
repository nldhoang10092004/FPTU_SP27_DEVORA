using Devora.Data.Entities;
using Devora.Repositories.Accounts;
using Devora.Repositories.Common;
using Devora.Services.Security;
using Microsoft.Extensions.Options;

namespace Devora.Services.Authentication;

public class SessionManager(
    IUserRepository userRepository,
    IUserSessionRepository userSessionRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    IAccessTokenIssuer accessTokenIssuer,
    IFieldEncryptor fieldEncryptor,
    IOptions<AuthenticationOptions> options,
    TimeProvider timeProvider) : ISessionManager
{
    private const int MaxUserAgentLength = 512;

    public async Task<AuthenticationTokensDto> StartSessionAsync(
        User user,
        string clientType,
        string? deviceName,
        ClientInfo clientInfo,
        CancellationToken cancellationToken)
    {
        var now = GetCurrentTime();
        var session = new UserSession
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            SecurityStamp = user.SecurityStamp,
            ClientType = clientType,
            DeviceName = deviceName,
            UserAgent = ShortenUserAgent(clientInfo.UserAgent),
            IpEnc = EncryptIpAddress(clientInfo.IpAddress),
            LastSeenAt = now,
            ExpiresAt = GetRefreshTokenExpiry(now),
            CreatedAt = now
        };
        userSessionRepository.Add(session);

        return await IssueTokensAsync(session, parentTokenId: null, now, cancellationToken);
    }

    public async Task<AuthenticationTokensDto> RotateRefreshTokenAsync(
        UserSession session,
        RefreshToken currentToken,
        CancellationToken cancellationToken)
    {
        var now = GetCurrentTime();

        // The database allows one current token per session, so the old token is saved as consumed first.
        currentToken.ConsumedAt = now;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        session.LastSeenAt = now;
        session.ExpiresAt = GetRefreshTokenExpiry(now);

        return await IssueTokensAsync(session, currentToken.Id, now, cancellationToken);
    }

    public async Task RevokeSessionAsync(
        UserSession session,
        string revokeReason,
        CancellationToken cancellationToken)
    {
        await RevokeAsync([session], revokeReason, cancellationToken);
    }

    public async Task RevokeAllSessionsAsync(User user, string revokeReason, CancellationToken cancellationToken)
    {
        user.SecurityStamp = Guid.NewGuid();

        var sessions = await userSessionRepository.GetUnrevokedByUserForUpdateAsync(user.Id, cancellationToken);
        await RevokeAsync(sessions, revokeReason, cancellationToken);
    }

    private async Task RevokeAsync(
        IReadOnlyCollection<UserSession> sessions,
        string revokeReason,
        CancellationToken cancellationToken)
    {
        var now = GetCurrentTime();

        foreach (var session in sessions)
        {
            session.RevokedAt = now;
            session.RevokeReason = revokeReason;
        }

        var sessionIds = sessions.Select(session => session.Id).ToList();
        var currentTokens = await refreshTokenRepository.GetCurrentBySessionsForUpdateAsync(
            sessionIds,
            cancellationToken);

        foreach (var currentToken in currentTokens)
        {
            currentToken.RevokedAt = now;
        }
    }

    private async Task<AuthenticationTokensDto> IssueTokensAsync(
        UserSession session,
        Guid? parentTokenId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var refreshTokenValue = RefreshTokenValue.Generate();
        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            SessionId = session.Id,
            TokenHash = refreshTokenValue.Hash,
            ParentTokenId = parentTokenId,
            ExpiresAt = session.ExpiresAt,
            CreatedAt = now
        };
        refreshTokenRepository.Add(refreshToken);

        var roleNames = await userRepository.GetRoleNamesAsync(session.UserId, cancellationToken);
        var accessToken = accessTokenIssuer.Issue(session, roleNames);

        return new AuthenticationTokensDto(
            accessToken.Value,
            accessToken.ExpiresAt,
            refreshTokenValue.RawToken,
            refreshToken.ExpiresAt);
    }

    private DateTime GetCurrentTime()
    {
        return timeProvider.GetUtcNow().UtcDateTime;
    }

    private DateTime GetRefreshTokenExpiry(DateTime now)
    {
        return now.AddDays(options.Value.RefreshTokenDays);
    }

    private byte[]? EncryptIpAddress(string? ipAddress)
    {
        if (ipAddress is null)
        {
            return null;
        }

        return fieldEncryptor.Encrypt(ipAddress);
    }

    private static string? ShortenUserAgent(string? userAgent)
    {
        if (userAgent is null || userAgent.Length <= MaxUserAgentLength)
        {
            return userAgent;
        }

        return userAgent.Substring(0, MaxUserAgentLength);
    }
}
