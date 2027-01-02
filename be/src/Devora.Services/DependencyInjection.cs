using Devora.Services.Audit;
using Devora.Services.Authentication;
using Devora.Services.Categories;
using Devora.Services.FileScanning;
using Devora.Services.Images;
using Devora.Services.ProductVersions;
using Devora.Services.Security;
using Devora.Services.Storage;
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
        services.AddAuthenticationServices(configuration);
        services.AddObjectStorage(configuration);
        services.AddSingleton<IImageValidator, ImageValidator>();
        services.AddScoped<IAuditWriter, AuditWriter>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddProductVersions(configuration);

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

    private static void AddAuthenticationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<AuthenticationOptions>, AuthenticationOptionsValidator>();
        services.AddOptions<AuthenticationOptions>()
            .Bind(configuration.GetSection(AuthenticationOptions.SectionName))
            .ValidateOnStart();

        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();
        services.AddScoped<ISessionManager, SessionManager>();
        services.AddScoped<ISessionValidator, SessionValidator>();
        services.AddScoped<ISignInService, SignInService>();
        services.AddScoped<ITokenRefreshService, TokenRefreshService>();
        services.AddScoped<ISignOutService, SignOutService>();
    }

    private static void AddObjectStorage(this IServiceCollection services, IConfiguration configuration)
    {
        // Checked on first use, not at start-up: most features can be developed without a storage server.
        services.AddSingleton<IValidateOptions<StorageOptions>, StorageOptionsValidator>();
        services.AddOptions<StorageOptions>()
            .Bind(configuration.GetSection(StorageOptions.SectionName));
        services.AddSingleton<IObjectStorage, S3ObjectStorage>();
    }

    private static void AddProductVersions(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ClamAvOptions>(configuration.GetSection(ClamAvOptions.SectionName));
        services.AddSingleton<IMalwareScanner, ClamAvScanner>();
        services.AddScoped<IFileScanService, FileScanService>();
        services.AddScoped<IVersionFileStore, VersionFileStore>();
        services.AddScoped<IProductVersionService, ProductVersionService>();
        services.AddScoped<IProductVersionStatusUpdater, ProductVersionStatusUpdater>();
    }
}
