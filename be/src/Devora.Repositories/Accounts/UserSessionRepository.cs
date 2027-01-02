using Devora.Data;
using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devora.Repositories.Accounts;

public class UserSessionRepository(DevoraDbContext dbContext) : IUserSessionRepository
{
    public void Add(UserSession session)
    {
        dbContext.UserSessions.Add(session);
    }

    public async Task<UserSession?> GetForUpdateAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        return await dbContext.UserSessions
            .FromSql($"SELECT * FROM user_sessions WHERE id = {sessionId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserSession>> GetUnrevokedByUserForUpdateAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserSessions
            .FromSql($"""
                SELECT * FROM user_sessions
                WHERE user_id = {userId} AND revoked_at IS NULL
                ORDER BY id
                FOR UPDATE
                """)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserSession?> FindWithUserAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        return await dbContext.UserSessions
            .AsNoTracking()
            .Include(session => session.User)
            .SingleOrDefaultAsync(session => session.Id == sessionId, cancellationToken);
    }
}
