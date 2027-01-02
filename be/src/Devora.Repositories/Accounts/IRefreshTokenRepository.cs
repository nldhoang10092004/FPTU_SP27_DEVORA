using Devora.Data.Entities;

namespace Devora.Repositories.Accounts;

public interface IRefreshTokenRepository
{
    void Add(RefreshToken refreshToken);

    /// <summary>The token together with its session, read-only and not locked.</summary>
    Task<RefreshToken?> FindByHashAsync(byte[] tokenHash, CancellationToken cancellationToken);

    Task<RefreshToken?> GetForUpdateAsync(Guid refreshTokenId, CancellationToken cancellationToken);

    /// <summary>Loads and locks the current (not consumed, not revoked) token of each session.</summary>
    Task<IReadOnlyList<RefreshToken>> GetCurrentBySessionsForUpdateAsync(
        IReadOnlyCollection<Guid> sessionIds,
        CancellationToken cancellationToken);
}
