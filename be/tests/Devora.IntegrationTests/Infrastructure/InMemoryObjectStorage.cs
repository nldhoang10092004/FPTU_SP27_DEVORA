using System.Collections.Concurrent;
using Devora.Services.Storage;

namespace Devora.IntegrationTests.Infrastructure;

/// <summary>Keeps objects in memory. The real storage is tested in Storage/S3ObjectStorageTests.</summary>
public class InMemoryObjectStorage : IObjectStorage
{
    private readonly ConcurrentDictionary<string, byte[]> objects = new();

    /// <summary>While true, every attempt to delete an object fails.</summary>
    public bool IsDeletingBroken { get; set; }

    public IReadOnlyCollection<string> Keys => objects.Keys.ToList();

    public Task CheckPrivateBucketAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public async Task UploadAsync(
        StorageArea area,
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        objects[GetPath(area, key)] = buffer.ToArray();
    }

    public Task<Stream> OpenReadAsync(StorageArea area, string key, CancellationToken cancellationToken)
    {
        return Task.FromResult<Stream>(new MemoryStream(GetObject(area, key)));
    }

    public Task CopyAsync(
        StorageArea area,
        string sourceKey,
        string destinationKey,
        CancellationToken cancellationToken)
    {
        objects[GetPath(area, destinationKey)] = GetObject(area, sourceKey);

        return Task.CompletedTask;
    }

    public Task DeleteAsync(StorageArea area, string key, CancellationToken cancellationToken)
    {
        if (IsDeletingBroken)
        {
            throw new IOException("The storage cannot delete objects.");
        }

        objects.TryRemove(GetPath(area, key), out _);

        return Task.CompletedTask;
    }

    public Uri CreatePresignedDownloadUrl(string key, string downloadFileName, TimeSpan lifetime)
    {
        throw new NotSupportedException();
    }

    public Uri GetPublicUrl(string key)
    {
        throw new NotSupportedException();
    }

    private byte[] GetObject(StorageArea area, string key)
    {
        return objects.TryGetValue(GetPath(area, key), out var content)
            ? content
            : throw new FileNotFoundException($"There is no object with the key '{key}'.");
    }

    private static string GetPath(StorageArea area, string key)
    {
        return $"{area}/{key}";
    }
}
