using System.Text;
using Devora.Services.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Devora.Api.Authentication;

/// <summary>Configures how access tokens are checked, with the same options that are used to issue them.</summary>
public class JwtBearerOptionsSetup(IOptions<AuthenticationOptions> authenticationOptions)
    : IConfigureNamedOptions<JwtBearerOptions>
{
    private static readonly TimeSpan AllowedClockSkew = TimeSpan.FromSeconds(30);

    public void Configure(JwtBearerOptions options)
    {
        Configure(JwtBearerDefaults.AuthenticationScheme, options);
    }

    public void Configure(string? name, JwtBearerOptions options)
    {
        var settings = authenticationOptions.Value;

        // Keep the claim names of the token ("sub", "role") instead of the long Microsoft names.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
            ClockSkew = AllowedClockSkew,
            NameClaimType = AccessTokenClaims.UserId,
            RoleClaimType = AccessTokenClaims.Role
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = RejectOutdatedTokenAsync
        };
    }

    // The signature stays valid until the token expires, so the session and the roles are checked on every request.
    private static async Task RejectOutdatedTokenAsync(TokenValidatedContext context)
    {
        var principal = context.Principal;
        var hasUserId = Guid.TryParse(principal?.FindFirst(AccessTokenClaims.UserId)?.Value, out var userId);
        var hasSessionId = Guid.TryParse(principal?.FindFirst(AccessTokenClaims.SessionId)?.Value, out var sessionId);
        var hasStamp = Guid.TryParse(principal?.FindFirst(AccessTokenClaims.SecurityStamp)?.Value, out var securityStamp);

        if (principal is null || !hasUserId || !hasSessionId || !hasStamp)
        {
            context.Fail("The access token does not contain the required claims.");
            return;
        }

        var roleNames = principal.FindAll(AccessTokenClaims.Role).Select(claim => claim.Value).ToList();
        var accessToken = new AccessTokenContent(userId, sessionId, securityStamp, roleNames);
        var sessionValidator = context.HttpContext.RequestServices.GetRequiredService<ISessionValidator>();
        var isSessionValid = await sessionValidator.IsValidAsync(
            accessToken,
            context.HttpContext.RequestAborted);

        if (!isSessionValid)
        {
            context.Fail("The session or the roles of the access token are no longer valid.");
        }
    }
}
