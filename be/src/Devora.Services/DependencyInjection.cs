using Devora.Services.Audit;
using Devora.Services.Authentication;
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
        services.AddAuthenticationServices(configuration);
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
}
