using Devora.Api.Authentication;
using Devora.Services.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Devora.Api.Extensions;

public static class AuthenticationExtensions
{
    /// <summary>Registers access token checks, the role policies and the current user.</summary>
    public static IServiceCollection AddApiAuthentication(this IServiceCollection services)
    {
        services.ConfigureOptions<JwtBearerOptionsSetup>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.Buyer, policy => policy.RequireRole(RoleNames.Buyer))
            .AddPolicy(AuthorizationPolicies.Seller, policy => policy.RequireRole(RoleNames.Seller))
            .AddPolicy(AuthorizationPolicies.Admin, policy => policy.RequireRole(RoleNames.Admin));

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpContextCurrentUser>();

        return services;
    }
}
