using Devora.Services.Storage;
using Microsoft.Extensions.Options;

namespace Devora.UnitTests.Storage;

public class S3ObjectStorageTests
{
    [Fact]
    public void Links_use_the_public_address()
    {
        using var storage = new S3ObjectStorage(Options.Create(CreateOptions()), TimeProvider.System);

        var publicUrl = storage.GetPublicUrl("avatars/a.png");
        var presignedUrl = storage.CreatePresignedDownloadUrl("product-versions/a", "mã nguồn.zip", TimeSpan.FromMinutes(5));

        Assert.Equal("https://files.example.test/public/avatars/a.png", publicUrl.ToString());
        Assert.StartsWith("https://files.example.test/private/product-versions/a?", presignedUrl.AbsoluteUri);
        Assert.Contains("X-Amz-Expires=300", presignedUrl.Query);
        Assert.Contains("attachment", presignedUrl.Query);
    }

    [Fact]
    public void Storage_key_is_random_and_keeps_only_the_server_extension()
    {
        var firstKey = StorageKey.Create(StorageFolders.Avatars, ".png");
        var secondKey = StorageKey.Create(StorageFolders.Avatars, ".png");

        Assert.Matches("^avatars/[0-9a-f]{32}\\.png$", firstKey);
        Assert.NotEqual(firstKey, secondKey);
    }

    [Fact]
    public void One_bucket_for_both_areas_is_rejected()
    {
        var options = CreateOptions();
        options.PrivateBucket = options.PublicBucket;

        var result = new StorageOptionsValidator().Validate(null, options);

        Assert.True(result.Failed);
    }

    private static StorageOptions CreateOptions()
    {
        return new StorageOptions
        {
            ServiceUrl = "http://storage:9000",
            PublicEndpointUrl = "https://files.example.test",
            AccessKey = "synthetic-access-key",
            SecretKey = "synthetic-secret-key",
            PublicBucket = "public",
            PrivateBucket = "private"
        };
    }
}
