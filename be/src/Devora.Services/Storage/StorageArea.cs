namespace Devora.Services.Storage;

public enum StorageArea
{
    /// <summary>Covers, gallery images and avatars. Anyone can read these objects.</summary>
    Public,

    /// <summary>Deliverables and identity documents. Readable only through the API or a presigned URL.</summary>
    Private
}
