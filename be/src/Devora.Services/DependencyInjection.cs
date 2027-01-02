using Devora.Services.Audit;
using Devora.Services.Categories;
using Devora.Services.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Devora.Services;

public static class DependencyInjection
{
    /// <summary>Registers every business service. Add new services here, not in Program.cs.</summary>
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);

        services.AddFieldEncryption(configuration);
        services.AddScoped<IAuditWriter, AuditWriter>();
        services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }

    private static void AddFieldEncryption(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<FieldEncryptionOptions>, FieldEncryptionOptionsValidator>();
        services.AddOptions<FieldEncryptionOptions>()
            .Bind(configuration.GetSection(FieldEncryptionOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IFieldEncryptor, AesGcmFieldEncryptor>();
    }
}
