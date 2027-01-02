using Devora.Data.Entities;
using Devora.Repositories.Accounts;
using Devora.Repositories.Common;
using Devora.Services.Audit;
using Devora.Services.Authentication;
using Devora.Services.Common;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Devora.UnitTests.Authentication;

public class TokenRefreshServiceTests
{
    private const string RawToken = "synthetic-refresh-token";

    private readonly FakeTimeProvider timeProvider = new(new DateTimeOffset(2027, 1, 2, 8, 0, 0, TimeSpan.Zero));
    private readonly ISessionManager sessionManager = Substitute.For<ISessionManager>();
    private readonly User user;
    private readonly UserSession session;
    private readonly RefreshToken refreshToken;
    private readonly TokenRefreshService tokenRefreshService;

    public TokenRefreshServiceTests()
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        user = new User { Id = Guid.NewGuid(), Status = UserStatuses.Active, SecurityStamp = Guid.NewGuid() };
        session = new UserSession
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            SecurityStamp = user.SecurityStamp,
            ExpiresAt = now.AddDays(30)
        };
        refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            SessionId = session.Id,
            Session = session,
            ExpiresAt = now.AddDays(30)
        };

        var userRepository = Substitute.For<IUserRepository>();
        var userSessionRepository = Substitute.For<IUserSessionRepository>();
        var refreshTokenRepository = Substitute.For<IRefreshTokenRepository>();
        userRepository.GetForUpdateAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        userSessionRepository.GetForUpdateAsync(session.Id, Arg.Any<CancellationToken>()).Returns(session);
        refreshTokenRepository.GetForUpdateAsync(refreshToken.Id, Arg.Any<CancellationToken>()).Returns(refreshToken);
        refreshTokenRepository
            .FindByHashAsync(
                Arg.Is<byte[]>(hash => hash.SequenceEqual(RefreshTokenValue.ComputeHash(RawToken))),
                Arg.Any<CancellationToken>())
            .Returns(refreshToken);

        tokenRefreshService = new TokenRefreshService(
            userRepository,
            userSessionRepository,
            refreshTokenRepository,
            Substitute.For<IUnitOfWork>(),
            sessionManager,
            Substitute.For<IAuditWriter>(),
            timeProvider);
    }

    [Fact]
    public async Task Valid_token_is_rotated()
    {
        await RefreshAsync(RawToken);

        await sessionManager.Received(1).RotateRefreshTokenAsync(
            session,
            refreshToken,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Unknown_token_is_rejected()
    {
        await AssertRefreshFailsAsync("unknown", "AUTH_INVALID_SESSION");
    }

    [Fact]
    public async Task Expired_token_is_rejected()
    {
        timeProvider.Advance(TimeSpan.FromDays(30));

        await AssertRefreshFailsAsync(RawToken, "AUTH_INVALID_SESSION");
    }

    [Fact]
    public async Task Consumed_token_revokes_the_session()
    {
        refreshToken.ConsumedAt = timeProvider.GetUtcNow().UtcDateTime;

        await AssertRefreshFailsAsync(RawToken, "AUTH_INVALID_SESSION");

        await sessionManager.Received(1).RevokeSessionAsync(
            session,
            SessionRevokeReasons.TokenReuse,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Changed_security_stamp_is_rejected()
    {
        user.SecurityStamp = Guid.NewGuid();

        await AssertRefreshFailsAsync(RawToken, "AUTH_INVALID_SESSION");
    }

    [Theory]
    [InlineData(UserStatuses.Locked)]
    [InlineData(UserStatuses.Banned)]
    public async Task Locked_or_banned_user_is_rejected(string status)
    {
        user.Status = status;

        await AssertRefreshFailsAsync(RawToken, "AUTH_ACCOUNT_UNAVAILABLE");
    }

    private async Task AssertRefreshFailsAsync(string rawToken, string expectedCode)
    {
        var exception = await Assert.ThrowsAsync<BusinessException>(() => RefreshAsync(rawToken));

        Assert.Equal(expectedCode, exception.Code);
        await sessionManager.DidNotReceiveWithAnyArgs().RotateRefreshTokenAsync(default!, default!, default);
    }

    private Task<AuthenticationTokensDto> RefreshAsync(string rawToken)
    {
        return tokenRefreshService.RefreshAsync(rawToken, new ClientInfo(null, null), CancellationToken.None);
    }
}
