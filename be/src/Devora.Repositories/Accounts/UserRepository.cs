using Devora.Data;
using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devora.Repositories.Accounts;

public class UserRepository(DevoraDbContext dbContext) : IUserRepository
{
    public async Task<Guid?> FindIdByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Where(user => user.Email == email)
            .Select(user => (Guid?)user.Id)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid?> FindIdByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Where(user => user.Username == username)
            .Select(user => (Guid?)user.Id)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<User?> GetForUpdateAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .FromSql($"SELECT * FROM users WHERE id = {userId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetRoleNamesAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.UserRoles
            .Where(userRole => userRole.UserId == userId)
            .Select(userRole => userRole.Role.Name)
            .OrderBy(roleName => roleName)
            .ToListAsync(cancellationToken);
    }
}
