using Devora.Services.Categories;
using Microsoft.Extensions.DependencyInjection;

namespace Devora.Services;

public static class DependencyInjection
{
    /// <summary>Registers every business service. Add new services here, not in Program.cs.</summary>
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }
}
