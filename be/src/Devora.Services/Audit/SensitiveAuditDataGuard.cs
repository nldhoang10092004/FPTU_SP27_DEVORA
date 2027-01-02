using System.Text.Json.Nodes;

namespace Devora.Services.Audit;

/// <summary>
/// Rejects audit data that has a field named like a secret. It checks names, not values:
/// callers are still responsible for not putting a secret into a field with a harmless name.
/// </summary>
public static class SensitiveAuditDataGuard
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

    private const string OtpFieldName = "otp";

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

        var isForbidden = normalizedName == OtpFieldName
            || ForbiddenNameParts.Any(forbiddenPart => normalizedName.Contains(forbiddenPart));

        if (isForbidden)
        {
            throw new ArgumentException($"The field '{fieldName}' must not be written to the audit log.");
        }
    }
}
