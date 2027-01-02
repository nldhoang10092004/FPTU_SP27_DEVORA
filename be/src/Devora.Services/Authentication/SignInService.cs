using Devora.Data.Entities;
using Devora.Repositories.Accounts;
using Devora.Repositories.Common;
using Devora.Services.Audit;
using Microsoft.Extensions.Options;

namespace Devora.Services.Authentication;

/// <summary>UC-003: sign in with email or username and password.</summary>
public class SignInService(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ISessionManager sessionManager,
    IAuditWriter auditWriter,
    IOptions<AuthenticationOptions> options,
    TimeProvider timeProvider) : ISignInService
{
    private const string UserEntityType = "users";

    public async Task<AuthenticationTokensDto> SignInAsync(
        SignInRequest request,
        ClientInfo clientInfo,
        CancellationToken cancellationToken)
    {
        var userId = await FindUserIdAsync(request.EmailOrUsername.Trim(), cancellationToken);

        if (userId is null)
        {
            passwordHasher.Verify(request.Password, passwordHash: null);
            throw AuthenticationErrors.InvalidCredentials();
        }

        // The lock makes parallel attempts on one account wait, so that no failed attempt is lost.
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var user = await userRepository.GetForUpdateAsync(userId.Value, cancellationToken)
            ?? throw AuthenticationErrors.InvalidCredentials();

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var isPasswordCorrect = passwordHasher.Verify(request.Password, user.PasswordHash);

        if (IsTemporarilyLockedOut(user, now))
        {
            throw AuthenticationErrors.InvalidCredentials();
        }

        if (!isPasswordCorrect)
        {
            RegisterFailedAttempt(user, now, clientInfo);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            throw AuthenticationErrors.InvalidCredentials();
        }

        EnsureAccountCanSignIn(user);

        user.AccessFailedCount = 0;
        user.LockoutEndAt = null;
        user.LastLoginAt = now;

        var tokens = await sessionManager.StartSessionAsync(
            user,
            request.ClientType,
            request.DeviceName,
            clientInfo,
            cancellationToken);
        WriteAuditEvent(AuthenticationAuditActions.SignedIn, user.Id, actorId: user.Id, clientInfo);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return tokens;
    }

    private async Task<Guid?> FindUserIdAsync(string emailOrUsername, CancellationToken cancellationToken)
    {
        // A username can never contain "@" (ck_users_username).
        if (emailOrUsername.Contains('@'))
        {
            return await userRepository.FindIdByEmailAsync(emailOrUsername, cancellationToken);
        }

        return await userRepository.FindIdByUsernameAsync(emailOrUsername.ToLowerInvariant(), cancellationToken);
    }

    private static bool IsTemporarilyLockedOut(User user, DateTime now)
    {
        return user.LockoutEndAt is not null && user.LockoutEndAt > now;
    }

    private void RegisterFailedAttempt(User user, DateTime now, ClientInfo clientInfo)
    {
        user.AccessFailedCount++;
        WriteAuditEvent(AuthenticationAuditActions.SignInFailed, user.Id, actorId: null, clientInfo);

        if (user.AccessFailedCount >= options.Value.MaxFailedSignIns)
        {
            user.AccessFailedCount = 0;
            user.LockoutEndAt = now.AddMinutes(options.Value.LockoutMinutes);
            WriteAuditEvent(AuthenticationAuditActions.LockedOut, user.Id, actorId: null, clientInfo);
        }
    }

    // Checked only after the password, so that a guest cannot learn the state of someone else's account.
    private static void EnsureAccountCanSignIn(User user)
    {
        if (user.Status != UserStatuses.Active)
        {
            throw AuthenticationErrors.AccountUnavailable();
        }

        if (user.EmailVerifiedAt is null)
        {
            throw AuthenticationErrors.EmailNotVerified();
        }
    }

    private void WriteAuditEvent(string action, Guid userId, Guid? actorId, ClientInfo clientInfo)
    {
        auditWriter.Write(new AuditEntry
        {
            Action = action,
            EntityType = UserEntityType,
            EntityId = userId.ToString(),
            ActorId = actorId,
            IpAddress = clientInfo.IpAddress
        });
    }
}
