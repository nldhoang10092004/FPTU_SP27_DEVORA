using Devora.Repositories.Accounts;
using Devora.Repositories.Audit;
using Devora.Repositories.Categories;
using Devora.Repositories.Common;
using Devora.Repositories.Files;
using Devora.Repositories.ProductVersions;
using Microsoft.Extensions.DependencyInjection;

namespace Devora.Repositories;

public static class DependencyInjection
{
    /// <summary>Registers every repository. Add new repositories here, not in Program.cs.</summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuditEventRepository, AuditEventRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserSessionRepository, UserSessionRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IStoredFileRepository, StoredFileRepository>();
        services.AddScoped<IProductVersionRepository, ProductVersionRepository>();

        return services;
    }
}
