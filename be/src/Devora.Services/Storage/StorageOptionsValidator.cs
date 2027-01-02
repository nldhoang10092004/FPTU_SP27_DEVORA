using Microsoft.Extensions.Options;

namespace Devora.Services.Storage;

public class StorageOptionsValidator : IValidateOptions<StorageOptions>
{
    public ValidateOptionsResult Validate(string? name, StorageOptions options)
    {
        var failures = new List<string>();

        AddFailureIfNotAnAddress(failures, nameof(options.ServiceUrl), options.ServiceUrl);
        AddFailureIfNotAnAddress(failures, nameof(options.PublicEndpointUrl), options.PublicEndpointUrl);
        AddFailureIfEmpty(failures, nameof(options.AccessKey), options.AccessKey);
        AddFailureIfEmpty(failures, nameof(options.SecretKey), options.SecretKey);
        AddFailureIfEmpty(failures, nameof(options.PublicBucket), options.PublicBucket);
        AddFailureIfEmpty(failures, nameof(options.PrivateBucket), options.PrivateBucket);

        // One shared bucket would make private files readable by everyone.
        if (options.PublicBucket == options.PrivateBucket)
        {
            failures.Add($"{StorageOptions.SectionName}: the public and the private bucket must be different.");
        }

        if (failures.Count > 0)
        {
            return ValidateOptionsResult.Fail(failures);
        }

        return ValidateOptionsResult.Success;
    }

    private static void AddFailureIfEmpty(List<string> failures, string settingName, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            failures.Add($"{StorageOptions.SectionName}:{settingName} is missing.");
        }
    }

    private static void AddFailureIfNotAnAddress(List<string> failures, string settingName, string value)
    {
        var isAddress = Uri.TryCreate(value, UriKind.Absolute, out var address)
            && (address.Scheme == Uri.UriSchemeHttp || address.Scheme == Uri.UriSchemeHttps);

        if (!isAddress)
        {
            failures.Add($"{StorageOptions.SectionName}:{settingName} must be an http or https address.");
        }
    }
}
