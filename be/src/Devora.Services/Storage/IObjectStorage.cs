namespace Devora.Services.Storage;

public interface IObjectStorage
{
    Task CheckPrivateBucketAsync(CancellationToken cancellationToken);

    /// <param name="area">Public or private area.</param>
    /// <param name="key">Key created by <see cref="StorageKey"/>.</param>
    /// <param name="content">Readable and seekable stream. The caller closes it.</param>
    /// <param name="contentType">Content type decided by the server.</param>
    /// <param name="cancellationToken">Cancels the upload.</param>
    Task UploadAsync(
        StorageArea area,
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken);

    /// <summary>Opens the content of an object. The caller closes the stream.</summary>
    Task<Stream> OpenReadAsync(StorageArea area, string key, CancellationToken cancellationToken);

    /// <summary>Copies an object inside one area. An existing object with the new key is replaced.</summary>
    Task CopyAsync(StorageArea area, string sourceKey, string destinationKey, CancellationToken cancellationToken);

    /// <summary>Deletes the object. Deleting an object that does not exist is not an error.</summary>
    Task DeleteAsync(StorageArea area, string key, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a temporary download link to a private object. Anyone who has the link can use it until it
    /// expires, so check the permission first and never log the link.
    /// </summary>
    Uri CreatePresignedDownloadUrl(string key, string downloadFileName, TimeSpan lifetime);

    /// <summary>The permanent address of an object in the public area.</summary>
    Uri GetPublicUrl(string key);
}
