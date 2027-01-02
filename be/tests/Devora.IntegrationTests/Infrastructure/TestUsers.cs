using Devora.Data;
using Devora.Data.Entities;
using Devora.Services.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Devora.IntegrationTests.Infrastructure;

/// <summary>Creates synthetic accounts for the tests.</summary>
public static class TestUsers
{
    public static readonly string Password = $"Synthetic-{Guid.NewGuid()}";

    public static async Task<User> CreateAsync(DevoraApiFactory factory, params string[] roleNames)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        var username = $"u{Guid.NewGuid():N}";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = $"{username}@example.test",
            Username = username,
            DisplayName = "Synthetic user",
            PasswordHash = passwordHasher.Hash(Password),
            EmailVerifiedAt = DateTime.UtcNow,
            Status = UserStatuses.Active,
            SecurityStamp = Guid.NewGuid()
        };
        dbContext.Users.Add(user);

        var roles = await dbContext.Roles.Where(role => roleNames.Contains(role.Name)).ToListAsync();

        foreach (var role in roles)
        {
            dbContext.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
        }

        await dbContext.SaveChangesAsync();

        return user;
    }
}
