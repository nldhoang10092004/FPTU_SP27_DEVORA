namespace Devora.Services.Storage;

/// <summary>First part of a storage key. Each purpose has its own folder.</summary>
public static class StorageFolders
{
    public const string Avatars = "avatars";
    public const string ProductMedia = "product-media";
    public const string ProductVersions = "product-versions";
    public const string IdentityDocuments = "identity-documents";

    /// <summary>Infected files. Nothing in the application creates a download link to this folder.</summary>
    public const string Quarantine = "quarantine";
}
