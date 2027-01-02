using System.Net;
using System.Text;
using Devora.Services.Storage;

namespace Devora.IntegrationTests.Storage;

[Trait("Requires", "Docker")]
public class S3ObjectStorageTests(StorageServer storageServer) : IClassFixture<StorageServer>
{
    private const string Content = "synthetic deliverable";

    private readonly S3ObjectStorage storage = storageServer.Storage;

    [Fact]
    public async Task Anonymous_request_cannot_read_a_private_object()
    {
        var key = await UploadAsync(StorageArea.Private);
        using var client = new HttpClient();

        var privateObjectUrl = $"{storageServer.Options.ServiceUrl}/{storageServer.Options.PrivateBucket}/{key}";
        var response = await client.GetAsync(privateObjectUrl);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Presigned_url_works_and_then_expires()
    {
        var key = await UploadAsync(StorageArea.Private);
        var lifetime = TimeSpan.FromSeconds(3);
        using var client = new HttpClient();

        var presignedUrl = storage.CreatePresignedDownloadUrl(key, "mã nguồn.zip", lifetime);
        var responseInTime = await client.GetAsync(presignedUrl);
        await Task.Delay(lifetime + TimeSpan.FromSeconds(2));
        var responseTooLate = await client.GetAsync(presignedUrl);

        Assert.Equal(HttpStatusCode.OK, responseInTime.StatusCode);
        Assert.Equal(Content, await responseInTime.Content.ReadAsStringAsync());
        Assert.Equal("attachment", responseInTime.Content.Headers.ContentDisposition?.DispositionType);
        Assert.True(responseInTime.Headers.CacheControl?.NoStore);
        Assert.Equal(HttpStatusCode.Forbidden, responseTooLate.StatusCode);
    }

    [Fact]
    public async Task Anonymous_request_can_read_a_public_object_until_it_is_deleted()
    {
        var key = await UploadAsync(StorageArea.Public);
        using var client = new HttpClient();

        var responseBeforeDelete = await client.GetAsync(storage.GetPublicUrl(key));
        await storage.DeleteAsync(StorageArea.Public, key, CancellationToken.None);
        var responseAfterDelete = await client.GetAsync(storage.GetPublicUrl(key));

        Assert.Equal(HttpStatusCode.OK, responseBeforeDelete.StatusCode);
        Assert.Equal("text/plain", responseBeforeDelete.Content.Headers.ContentType?.MediaType);
        Assert.NotEqual(HttpStatusCode.OK, responseAfterDelete.StatusCode);
    }

    private async Task<string> UploadAsync(StorageArea area)
    {
        var key = StorageKey.Create("test");
        using var content = new MemoryStream(Encoding.UTF8.GetBytes(Content));

        await storage.UploadAsync(area, key, content, "text/plain", CancellationToken.None);

        return key;
    }
}
