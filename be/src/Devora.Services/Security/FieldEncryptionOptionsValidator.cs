using Microsoft.Extensions.Options;

namespace Devora.Services.Security;

/// <summary>Stops the application at start-up when the encryption key is missing or has the wrong length.</summary>
public class FieldEncryptionOptionsValidator : IValidateOptions<FieldEncryptionOptions>
{
    private const int KeySizeInBytes = 32;

    public ValidateOptionsResult Validate(string? name, FieldEncryptionOptions options)
    {
        var decodedKey = new byte[KeySizeInBytes];
        var isBase64 = Convert.TryFromBase64String(options.Key, decodedKey, out var decodedLength);

        if (!isBase64 || decodedLength != KeySizeInBytes)
        {
            return ValidateOptionsResult.Fail(
                $"{FieldEncryptionOptions.SectionName}:Key must be a Base64 string of exactly {KeySizeInBytes} bytes.");
        }

        return ValidateOptionsResult.Success;
    }
}
