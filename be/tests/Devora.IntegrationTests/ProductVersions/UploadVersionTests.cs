using System.Net;
using System.Security.Cryptography;
using System.Text;
using Devora.IntegrationTests.Infrastructure;
using Devora.Services.Authentication;
using Devora.Services.FileScanning;
using Devora.Services.ProductVersions;

namespace Devora.IntegrationTests.ProductVersions;

[Collection(ApiCollection.Name)]
public sealed class UploadVersionTests(DevoraApiFactory factory) : IDisposable
{
    private readonly ProductVersionApi api = new(factory);

    public void Dispose()
    {
        api.Dispose();
    }

    [Fact]
    public async Task Upload_stores_the_file_and_queues_its_scan()
    {
        var productId = await api.SignInAsSellerWithProductAsync();

        var version = await api.UploadVersionAsync(productId, "content");

        var file = Assert.Single(version.Files);
        var expectedSha256 = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes("content")));
        Assert.Equal(ProductVersionStatuses.Scanning, version.Status);
        Assert.Equal(FileScanStatuses.Pending, file.ScanStatus);
        Assert.Equal(expectedSha256, file.Sha256);
        Assert.Equal("file-0.zip", file.FileName);
        Assert.Equal(TimeSpan.Zero, Assert.Single(api.Scheduler.GetScans(file.Id)).Delay);
        Assert.StartsWith("Private/product-versions/", Assert.Single(api.Storage.Keys));
    }

    [Fact]
    public async Task Another_seller_cannot_upload_or_read_versions()
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        await api.SignInAsNewUserAsync(RoleNames.Seller);

        var uploadResponse = await api.PostVersionAsync(productId, "1.0.0", "content");
        var readResponse = await api.GetVersionsResponseAsync(productId);

        Assert.Equal(HttpStatusCode.NotFound, uploadResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, readResponse.StatusCode);
        Assert.Empty(api.Storage.Keys);
    }

    [Fact]
    public async Task Buyer_cannot_upload()
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        await api.SignInAsNewUserAsync(RoleNames.Buyer);

        var response = await api.PostVersionAsync(productId, "1.0.0", "content");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("ARCHIVED")]
    [InlineData("SUSPENDED")]
    public async Task Archived_or_suspended_product_gets_no_new_version(string productStatus)
    {
        var productId = await api.SignInAsSellerWithProductAsync(productStatus);

        var response = await api.PostVersionAsync(productId, "1.0.0", "content");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Empty(api.Storage.Keys);
    }

    [Fact]
    public async Task Concurrent_uploads_with_one_label_create_one_version_and_leave_no_unused_file()
    {
        var productId = await api.SignInAsSellerWithProductAsync();

        var responses = await Task.WhenAll(
            Enumerable.Range(0, 4).Select(_ => api.PostVersionAsync(productId, "1.0.0", "content")));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
        Assert.Equal(3, responses.Count(response => response.StatusCode == HttpStatusCode.Conflict));
        Assert.Single(api.Storage.Keys);
    }

    [Theory]
    [InlineData("has space", "content")]
    [InlineData("1.0.0", "")]
    public async Task Invalid_label_or_empty_file_is_rejected(string versionLabel, string content)
    {
        var productId = await api.SignInAsSellerWithProductAsync();

        var response = await api.PostVersionAsync(productId, versionLabel, content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(api.Storage.Keys);
    }

    [Fact]
    public async Task Version_without_a_file_or_with_too_many_files_is_rejected()
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        var tooManyFiles = Enumerable.Repeat("content", ProductVersionLimits.MaxFiles + 1).ToArray();

        var responseWithoutFile = await api.PostVersionAsync(productId, "1.0.0");
        var responseWithTooManyFiles = await api.PostVersionAsync(productId, "1.0.0", tooManyFiles);

        Assert.Equal(HttpStatusCode.BadRequest, responseWithoutFile.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, responseWithTooManyFiles.StatusCode);
    }
}
