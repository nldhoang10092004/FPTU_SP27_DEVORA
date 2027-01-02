namespace Devora.Services.ProductVersions;

public static class ProductVersionLimits
{
    /// <summary>500 MB per file (BR-15, ck_stored_files_size).</summary>
    public const long MaxFileSizeInBytes = 500L * 1024 * 1024;

    /// <summary>Technical limit that keeps one request from filling the disk of the server.</summary>
    public const int MaxFiles = 5;

    public const int MaxFileNameLength = 255;

    public const int MaxChangelogLength = 4000;

    /// <summary>Same rule as ck_product_versions_label.</summary>
    public const string LabelPattern = "^[0-9A-Za-z.+-]{1,30}$";
}
