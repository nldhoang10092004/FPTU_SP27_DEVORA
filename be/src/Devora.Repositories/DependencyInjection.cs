using Devora.Repositories.Categories;
using Microsoft.Extensions.DependencyInjection;

namespace Devora.Repositories;

public static class DependencyInjection
{
    /// <summary>Registers every repository. Add new repositories here, not in Program.cs.</summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        return services;
    }
}
