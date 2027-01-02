using System.Text;
using Microsoft.Extensions.Options;

namespace Devora.Services.Authentication;

/// <summary>Stops the application at start-up when the signing key is missing or too short for HMAC-SHA256.</summary>
public class AuthenticationOptionsValidator : IValidateOptions<AuthenticationOptions>
{
    private const int MinimumKeySizeInBytes = 32;

    public ValidateOptionsResult Validate(string? name, AuthenticationOptions options)
    {
        if (Encoding.UTF8.GetByteCount(options.SigningKey) < MinimumKeySizeInBytes)
        {
            return ValidateOptionsResult.Fail(
                $"{AuthenticationOptions.SectionName}:SigningKey must have at least {MinimumKeySizeInBytes} bytes.");
        }

        return ValidateOptionsResult.Success;
    }
}
