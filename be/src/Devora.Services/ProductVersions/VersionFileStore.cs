using System.Security.Cryptography;
using Devora.Data.Entities;
using Devora.Services.FileScanning;
using Devora.Services.Storage;
using Microsoft.Extensions.Logging;

namespace Devora.Services.ProductVersions;

public class VersionFileStore(
    IObjectStorage objectStorage,
    TimeProvider timeProvider,
    ILogger<VersionFileStore> logger) : IVersionFileStore
{
    private const string FilePurpose = "PRODUCT_VERSION";

    // The type sent by the browser is not trusted, and deliverables are only ever downloaded.
    private const string ContentType = "application/octet-stream";

    public async Task<IReadOnlyList<StoredFile>> StoreAsync(
        Guid uploaderId,
        IReadOnlyList<NewVersionFile> files,
        CancellationToken cancellationToken)
    {
        var storedFiles = new List<StoredFile>();

        try
        {
            foreach (var file in files)
            {
                storedFiles.Add(await StoreFileAsync(uploaderId, file, cancellationToken));
            }
        }
        catch
        {
            await RemoveAsync(storedFiles);
            throw;
        }

        return storedFiles;
    }

    public async Task RemoveAsync(IReadOnlyCollection<StoredFile> files)
    {
        foreach (var file in files)
        {
            try
            {
                // Not cancelled together with the request: the clean-up must still run.
                await objectStorage.DeleteAsync(StorageArea.Private, file.StorageKey, CancellationToken.None);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "The unused object {StorageKey} could not be removed", file.StorageKey);
            }
        }
    }

    private async Task<StoredFile> StoreFileAsync(
        Guid uploaderId,
        NewVersionFile file,
        CancellationToken cancellationToken)
    {
        await using var content = file.OpenContent();
        var sha256 = await SHA256.HashDataAsync(content, cancellationToken);
        content.Position = 0;

        var storageKey = StorageKey.Create(StorageFolders.ProductVersions);
        await objectStorage.UploadAsync(StorageArea.Private, storageKey, content, ContentType, cancellationToken);

        return new StoredFile
        {
            Id = Guid.NewGuid(),
            UploadedBy = uploaderId,
            Purpose = FilePurpose,
            StorageKey = storageKey,
            FileName = file.FileName,
            ContentType = ContentType,
            SizeBytes = file.SizeInBytes,
            Sha256 = Convert.ToHexStringLower(sha256),
            ScanStatus = FileScanStatuses.Pending,
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime
        };
    }
}
