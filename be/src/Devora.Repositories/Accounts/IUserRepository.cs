using Devora.Data.Entities;

namespace Devora.Repositories.Accounts;

public interface IUserRepository
{
    Task<Guid?> FindIdByEmailAsync(string email, CancellationToken cancellationToken);

    Task<Guid?> FindIdByUsernameAsync(string username, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the user and locks the row until the transaction ends.
    /// To avoid deadlocks, always lock in this order: user, session, refresh token.
    /// </summary>
    Task<User?> GetForUpdateAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetRoleNamesAsync(Guid userId, CancellationToken cancellationToken);
}
