using Devora.Data.Entities;

namespace Devora.Repositories.Accounts;

public interface IUserSessionRepository
{
    void Add(UserSession session);

    Task<UserSession?> GetForUpdateAsync(Guid sessionId, CancellationToken cancellationToken);

    /// <summary>Loads and locks every session of the user that is not revoked yet.</summary>
    Task<IReadOnlyList<UserSession>> GetUnrevokedByUserForUpdateAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>The session together with its user, read-only.</summary>
    Task<UserSession?> FindWithUserAsync(Guid sessionId, CancellationToken cancellationToken);
}
