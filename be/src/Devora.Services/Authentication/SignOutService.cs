using Devora.Data.Entities;
using Devora.Repositories.Accounts;
using Devora.Repositories.Common;
using Devora.Services.Audit;

namespace Devora.Services.Authentication;

/// <summary>UC-006: ends the current session or every session of the user.</summary>
public class SignOutService(
    IUserRepository userRepository,
    IUserSessionRepository userSessionRepository,
    IUnitOfWork unitOfWork,
    ISessionManager sessionManager,
    IAuditWriter auditWriter) : ISignOutService
{
    private const string UserEntityType = "users";
    private const string SessionEntityType = "user_sessions";

    public async Task SignOutAsync(
        Guid userId,
        Guid sessionId,
        ClientInfo clientInfo,
        CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        await LockUserAsync(userId, cancellationToken);
        var session = await userSessionRepository.GetForUpdateAsync(sessionId, cancellationToken);

        if (session is null || session.UserId != userId || session.RevokedAt is not null)
        {
            return;
        }

        await sessionManager.RevokeSessionAsync(session, SessionRevokeReasons.Logout, cancellationToken);
        WriteAuditEvent(
            AuthenticationAuditActions.SignedOut,
            SessionEntityType,
            session.Id,
            userId,
            clientInfo);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SignOutEverywhereAsync(Guid userId, ClientInfo clientInfo, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var user = await LockUserAsync(userId, cancellationToken);

        await sessionManager.RevokeAllSessionsAsync(user, SessionRevokeReasons.LogoutAll, cancellationToken);
        WriteAuditEvent(
            AuthenticationAuditActions.SignedOutEverywhere,
            UserEntityType,
            userId,
            userId,
            clientInfo);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<User> LockUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await userRepository.GetForUpdateAsync(userId, cancellationToken)
            ?? throw AuthenticationErrors.InvalidSession();
    }

    private void WriteAuditEvent(
        string action,
        string entityType,
        Guid entityId,
        Guid actorId,
        ClientInfo clientInfo)
    {
        auditWriter.Write(new AuditEntry
        {
            Action = action,
            EntityType = entityType,
            EntityId = entityId.ToString(),
            ActorId = actorId,
            IpAddress = clientInfo.IpAddress
        });
    }
}
