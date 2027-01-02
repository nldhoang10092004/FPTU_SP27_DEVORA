using Devora.Data;
using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devora.Repositories.Accounts;

public class RefreshTokenRepository(DevoraDbContext dbContext) : IRefreshTokenRepository
{
    public void Add(RefreshToken refreshToken)
    {
        dbContext.RefreshTokens.Add(refreshToken);
    }

    public async Task<RefreshToken?> FindByHashAsync(byte[] tokenHash, CancellationToken cancellationToken)
    {
        return await dbContext.RefreshTokens
            .AsNoTracking()
            .Include(refreshToken => refreshToken.Session)
            .SingleOrDefaultAsync(refreshToken => refreshToken.TokenHash == tokenHash, cancellationToken);
    }

    public async Task<RefreshToken?> GetForUpdateAsync(Guid refreshTokenId, CancellationToken cancellationToken)
    {
        return await dbContext.RefreshTokens
            .FromSql($"SELECT * FROM refresh_tokens WHERE id = {refreshTokenId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RefreshToken>> GetCurrentBySessionsForUpdateAsync(
        IReadOnlyCollection<Guid> sessionIds,
        CancellationToken cancellationToken)
    {
        var sessionIdArray = sessionIds.ToArray();

        return await dbContext.RefreshTokens
            .FromSql($"""
                SELECT * FROM refresh_tokens
                WHERE session_id = ANY ({sessionIdArray}) AND consumed_at IS NULL AND revoked_at IS NULL
                ORDER BY id
                FOR UPDATE
                """)
            .ToListAsync(cancellationToken);
    }
}
