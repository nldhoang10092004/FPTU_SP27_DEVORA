namespace Devora.Api.Extensions;

public static class CorsExtensions
{
    public const string FrontendPolicy = "frontend";

    /// <summary>Allows the web app origins listed in "Cors:AllowedOrigins" to call the API.</summary>
    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        return services.AddCors(options => options.AddPolicy(FrontendPolicy, policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()));
    }
}
