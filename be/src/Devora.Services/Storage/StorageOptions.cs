namespace Devora.Services.Storage;

public class StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>Address that the API uses to reach the S3-compatible storage.</summary>
    public string ServiceUrl { get; set; } = string.Empty;

    /// <summary>Address that browsers use to reach the same storage. Links to files start with it.</summary>
    public string PublicEndpointUrl { get; set; } = string.Empty;

    public string Region { get; set; } = "us-east-1";

    /// <summary>Comes from user-secrets or an environment variable.</summary>
    public string AccessKey { get; set; } = string.Empty;

    /// <summary>Comes from user-secrets or an environment variable.</summary>
    public string SecretKey { get; set; } = string.Empty;

    public string PublicBucket { get; set; } = string.Empty;

    public string PrivateBucket { get; set; } = string.Empty;
}
