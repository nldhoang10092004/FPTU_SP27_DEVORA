namespace Devora.Services.Security;

public class FieldEncryptionOptions
{
    public const string SectionName = "FieldEncryption";

    /// <summary>256-bit key in Base64. Comes from user-secrets or an environment variable, never from appsettings.</summary>
    public string Key { get; set; } = string.Empty;
}
