using System.Text;
using Devora.Data.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Devora.Services.Authentication;

public class JwtAccessTokenIssuer(IOptions<AuthenticationOptions> options, TimeProvider timeProvider) : IAccessTokenIssuer
{
    private readonly AuthenticationOptions authenticationOptions = options.Value;

    public AccessToken Issue(UserSession session, IReadOnlyCollection<string> roleNames)
    {
        var issuedAt = timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = issuedAt.AddMinutes(authenticationOptions.AccessTokenMinutes);
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authenticationOptions.SigningKey));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = authenticationOptions.Issuer,
            Audience = authenticationOptions.Audience,
            IssuedAt = issuedAt,
            NotBefore = issuedAt,
            Expires = expiresAt,
            Claims = new Dictionary<string, object>
            {
                [AccessTokenClaims.UserId] = session.UserId.ToString(),
                [AccessTokenClaims.SessionId] = session.Id.ToString(),
                [AccessTokenClaims.SecurityStamp] = session.SecurityStamp.ToString(),
                [AccessTokenClaims.Role] = roleNames.ToArray()
            },
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)
        };

        var tokenValue = new JsonWebTokenHandler().CreateToken(tokenDescriptor);

        return new AccessToken(tokenValue, expiresAt);
    }
}
