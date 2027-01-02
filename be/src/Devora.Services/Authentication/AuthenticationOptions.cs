namespace Devora.Services.Authentication;

public class AuthenticationOptions
{
    public const string SectionName = "Authentication";

    public string Issuer { get; set; } = "devora-api";

    public string Audience { get; set; } = "devora-clients";

    /// <summary>Secret for signing access tokens. Comes from user-secrets or an environment variable.</summary>
    public string SigningKey { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 15;

    public int RefreshTokenDays { get; set; } = 30;

    public int MaxFailedSignIns { get; set; } = 5;

    public int LockoutMinutes { get; set; } = 15;
}
