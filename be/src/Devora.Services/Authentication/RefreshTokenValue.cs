using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;

namespace Devora.Services.Authentication;

/// <summary>An opaque refresh token. The client gets the raw value; the database stores only its SHA-256 hash.</summary>
public record RefreshTokenValue(string RawToken, byte[] Hash)
{
    private const int TokenSizeInBytes = 32;

    public static RefreshTokenValue Generate()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(TokenSizeInBytes);
        var rawToken = WebEncoders.Base64UrlEncode(randomBytes);

        return new RefreshTokenValue(rawToken, ComputeHash(rawToken));
    }

    public static byte[] ComputeHash(string rawToken)
    {
        return SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
    }
}
