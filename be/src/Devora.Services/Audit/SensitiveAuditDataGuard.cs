using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Devora.Services.Audit;

/// <summary>
/// Rejects audit data that has a field named like a secret. It checks names, not values:
/// callers are still responsible for not putting a secret into a field with a harmless name.
/// </summary>
public static partial class SensitiveAuditDataGuard
{
    private static readonly string[] ForbiddenNameParts =
    [
        "password",
        "token",
        "secret",
        "otpcode",
        "idnumber",
        "identitynumber"
    ];

    private const string OtpWord = "otp";

    public static void EnsureNoSensitiveFields(JsonNode? node)
    {
        if (node is JsonObject jsonObject)
        {
            foreach (var property in jsonObject)
            {
                EnsureFieldNameIsAllowed(property.Key);
                EnsureNoSensitiveFields(property.Value);
            }
        }
        else if (node is JsonArray jsonArray)
        {
            foreach (var item in jsonArray)
            {
                EnsureNoSensitiveFields(item);
            }
        }
    }

    private static void EnsureFieldNameIsAllowed(string fieldName)
    {
        var normalizedName = fieldName
            .Replace("_", string.Empty)
            .Replace("-", string.Empty)
            .ToLowerInvariant();

        var isForbidden = ContainsOtpWord(fieldName)
            || ForbiddenNameParts.Any(forbiddenPart => normalizedName.Contains(forbiddenPart));

        if (isForbidden)
        {
            throw new ArgumentException($"The field '{fieldName}' must not be written to the audit log.");
        }
    }

    // "otp" is too short to search in the whole name: "footprint" is harmless, "emailOtp" and "reset_otp" are not.
    private static bool ContainsOtpWord(string fieldName)
    {
        return WordPattern()
            .Matches(fieldName)
            .Select(match => match.Value.ToLowerInvariant())
            .Any(word => word.StartsWith(OtpWord, StringComparison.Ordinal) || word.EndsWith(OtpWord, StringComparison.Ordinal));
    }

    // Splits camelCase, PascalCase and names with separators: "emailOTPCode" gives "email", "OTP" and "Code".
    [GeneratedRegex("[A-Z]+(?![a-z])|[A-Z]?[a-z]+")]
    private static partial Regex WordPattern();
}
