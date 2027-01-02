using Devora.Data.Entities;
using Devora.Repositories.Accounts;
using Devora.Repositories.Common;
using Devora.Services.Audit;
using Devora.Services.Authentication;
using Devora.Services.Common;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Devora.UnitTests.Authentication;

public class SignInServiceTests
{
    private const string CorrectPassword = "correct";
    private const string PasswordHash = "stored-hash";

    private readonly FakeTimeProvider timeProvider = new(new DateTimeOffset(2027, 1, 2, 8, 0, 0, TimeSpan.Zero));
    private readonly IUserRepository userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly ISessionManager sessionManager = Substitute.For<ISessionManager>();
    private readonly SignInService signInService;

    private readonly User user = new()
    {
        Id = Guid.NewGuid(),
        Username = "synthetic",
        PasswordHash = PasswordHash,
        Status = UserStatuses.Active,
        EmailVerifiedAt = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    public SignInServiceTests()
    {
        userRepository.FindIdByUsernameAsync(user.Username, Arg.Any<CancellationToken>()).Returns(user.Id);
        userRepository.GetForUpdateAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        passwordHasher.Verify(CorrectPassword, PasswordHash).Returns(true);

        signInService = new SignInService(
            userRepository,
            Substitute.For<IUnitOfWork>(),
            passwordHasher,
            sessionManager,
            Substitute.For<IAuditWriter>(),
            Options.Create(new AuthenticationOptions()),
            timeProvider);
    }

    [Fact]
    public async Task Fifth_consecutive_failure_locks_sign_in_for_15_minutes()
    {
        await FailSignInAsync(times: 5);

        Assert.Equal(timeProvider.GetUtcNow().UtcDateTime.AddMinutes(15), user.LockoutEndAt);
        await AssertSignInFailsAsync(CorrectPassword, "AUTH_INVALID_CREDENTIALS");
    }

    [Fact]
    public async Task Four_failures_do_not_lock_sign_in()
    {
        await FailSignInAsync(times: 4);

        await SignInAsync(CorrectPassword);

        Assert.Equal(0, user.AccessFailedCount);
        await AssertSessionStartedAsync();
    }

    [Fact]
    public async Task Sign_in_works_again_after_the_lockout_ends()
    {
        await FailSignInAsync(times: 5);
        timeProvider.Advance(TimeSpan.FromMinutes(15));

        await SignInAsync(CorrectPassword);

        Assert.Null(user.LockoutEndAt);
        await AssertSessionStartedAsync();
    }

    [Fact]
    public async Task Attempts_during_the_lockout_do_not_extend_it()
    {
        await FailSignInAsync(times: 5);
        var lockoutEndAt = user.LockoutEndAt;
        timeProvider.Advance(TimeSpan.FromMinutes(10));

        await FailSignInAsync(times: 5);

        Assert.Equal(lockoutEndAt, user.LockoutEndAt);
    }

    [Theory]
    [InlineData(UserStatuses.Locked)]
    [InlineData(UserStatuses.Banned)]
    public async Task Locked_or_banned_account_is_told_only_after_the_correct_password(string status)
    {
        user.Status = status;

        await AssertSignInFailsAsync("wrong", "AUTH_INVALID_CREDENTIALS");
        await AssertSignInFailsAsync(CorrectPassword, "AUTH_ACCOUNT_UNAVAILABLE");
    }

    [Fact]
    public async Task Email_must_be_verified()
    {
        user.EmailVerifiedAt = null;

        await AssertSignInFailsAsync(CorrectPassword, "AUTH_EMAIL_NOT_VERIFIED");
    }

    [Fact]
    public async Task Unknown_account_still_costs_one_password_check()
    {
        var request = new SignInRequest { EmailOrUsername = "nobody", Password = "wrong", ClientType = ClientTypes.Web };

        await Assert.ThrowsAsync<BusinessException>(
            () => signInService.SignInAsync(request, new ClientInfo(null, null), CancellationToken.None));

        passwordHasher.Received(1).Verify("wrong", null);
    }

    private async Task FailSignInAsync(int times)
    {
        for (var attempt = 0; attempt < times; attempt++)
        {
            await AssertSignInFailsAsync("wrong", "AUTH_INVALID_CREDENTIALS");
        }
    }

    private async Task AssertSignInFailsAsync(string password, string expectedCode)
    {
        var exception = await Assert.ThrowsAsync<BusinessException>(() => SignInAsync(password));

        Assert.Equal(expectedCode, exception.Code);
    }

    private Task<AuthenticationTokensDto> SignInAsync(string password)
    {
        var request = new SignInRequest
        {
            EmailOrUsername = user.Username,
            Password = password,
            ClientType = ClientTypes.Web
        };

        return signInService.SignInAsync(request, new ClientInfo(null, null), CancellationToken.None);
    }

    private async Task AssertSessionStartedAsync()
    {
        await sessionManager.Received(1).StartSessionAsync(
            user,
            ClientTypes.Web,
            null,
            Arg.Any<ClientInfo>(),
            Arg.Any<CancellationToken>());
    }
}
