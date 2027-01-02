using System.Text;
using Microsoft.Extensions.Options;

namespace Devora.Services.Authentication;

/// <summary>
/// Stops the application at start-up when the signing key is too short for HMAC-SHA256,
/// or when a limit is not positive. A lockout of 0 minutes, for example, would never lock an account.
/// </summary>
public class AuthenticationOptionsValidator : IValidateOptions<AuthenticationOptions>
{
    private const int MinimumKeySizeInBytes = 32;

    public ValidateOptionsResult Validate(string? name, AuthenticationOptions options)
    {
        var failures = new List<string>();

        if (Encoding.UTF8.GetByteCount(options.SigningKey) < MinimumKeySizeInBytes)
        {
            failures.Add(
                $"{AuthenticationOptions.SectionName}:SigningKey must have at least {MinimumKeySizeInBytes} bytes.");
        }

        AddFailureIfNotPositive(failures, nameof(options.AccessTokenMinutes), options.AccessTokenMinutes);
        AddFailureIfNotPositive(failures, nameof(options.RefreshTokenDays), options.RefreshTokenDays);
        AddFailureIfNotPositive(failures, nameof(options.MaxFailedSignIns), options.MaxFailedSignIns);
        AddFailureIfNotPositive(failures, nameof(options.LockoutMinutes), options.LockoutMinutes);

        if (failures.Count > 0)
        {
            return ValidateOptionsResult.Fail(failures);
        }

        return ValidateOptionsResult.Success;
    }

    private static void AddFailureIfNotPositive(List<string> failures, string settingName, int value)
    {
        if (value <= 0)
        {
            failures.Add($"{AuthenticationOptions.SectionName}:{settingName} must be greater than 0.");
        }
    }
}
