using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Devora.Data;
using Devora.Data.Entities;
using Devora.IntegrationTests.Infrastructure;
using Devora.Services.Authentication;
using Devora.Services.FileScanning;
using Devora.Services.ProductVersions;
using Devora.Services.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Devora.IntegrationTests.ProductVersions;

/// <summary>The API with a fake storage and a fake scanner, and helper methods for the version endpoints.</summary>
public sealed class ProductVersionApi : IDisposable
{
    private readonly DevoraApiFactory factory;
    private readonly WebApplicationFactory<Program> api;
    private readonly HttpClient client;

    public ProductVersionApi(DevoraApiFactory factory, bool runBackgroundJobs = false)
    {
        this.factory = factory;
        api = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("BackgroundJobs:Enabled", runBackgroundJobs.ToString());
            builder.ConfigureTestServices(services =>
            {
                services.Replace(ServiceDescriptor.Singleton<IObjectStorage>(Storage));
                services.Replace(ServiceDescriptor.Singleton<IMalwareScanner>(Scanner));

                if (!runBackgroundJobs)
                {
                    services.Replace(ServiceDescriptor.Singleton<IFileScanScheduler>(Scheduler));
                }
            });
        });
        client = api.CreateClient();
    }

    public InMemoryObjectStorage Storage { get; } = new();

    public FakeMalwareScanner Scanner { get; } = new();

    public RecordingFileScanScheduler Scheduler { get; } = new();

    public void Dispose()
    {
        client.Dispose();
        api.Dispose();
    }

    /// <summary>Creates an account and signs in. The access token is used by the following requests.</summary>
    public async Task<Guid> SignInAsNewUserAsync(string roleName)
    {
        var user = await TestUsers.CreateAsync(factory, roleName);
        var response = await client.PostAsJsonAsync("api/auth/sign-in", new SignInRequest
        {
            EmailOrUsername = user.Username,
            Password = TestUsers.Password,
            ClientType = ClientTypes.Web
        });
        response.EnsureSuccessStatusCode();

        var tokens = await response.Content.ReadFromJsonAsync<AuthenticationTokensDto>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens?.AccessToken);

        return user.Id;
    }

    public async Task<Guid> SignInAsSellerWithProductAsync(string productStatus = "DRAFT")
    {
        var sellerId = await SignInAsNewUserAsync(RoleNames.Seller);

        return await TestProducts.CreateAsync(api.Services, sellerId, productStatus);
    }

    public async Task<HttpResponseMessage> PostVersionAsync(
        Guid productId,
        string versionLabel,
        params string[] fileContents)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(versionLabel), "VersionLabel");

        for (var index = 0; index < fileContents.Length; index++)
        {
            var file = new ByteArrayContent(Encoding.UTF8.GetBytes(fileContents[index]));
            form.Add(file, "Files", $"file-{index}.zip");
        }

        return await client.PostAsync(GetVersionsUrl(productId), form);
    }

    public async Task<ProductVersionDto> UploadVersionAsync(Guid productId, params string[] fileContents)
    {
        var response = await PostVersionAsync(productId, "1.0.0", fileContents);
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
        var version = await response.Content.ReadFromJsonAsync<ProductVersionDto>();

        return Assert.IsType<ProductVersionDto>(version);
    }

    public Task<HttpResponseMessage> GetVersionsResponseAsync(Guid productId)
    {
        return client.GetAsync(GetVersionsUrl(productId));
    }

    public async Task<ProductVersionDto> GetOnlyVersionAsync(Guid productId)
    {
        var versions = await client.GetFromJsonAsync<List<ProductVersionDto>>(GetVersionsUrl(productId));

        return Assert.Single(versions ?? []);
    }

    public Task<HttpResponseMessage> GetReadinessAsync()
    {
        return client.GetAsync("health/ready");
    }

    /// <summary>Runs the scan job that was scheduled last for the file.</summary>
    public Task ScanAsync(Guid fileId)
    {
        return ScanAsync(fileId, Scheduler.GetScans(fileId).Last().PreviousFailedScans);
    }

    public async Task ScanAsync(Guid fileId, int previousFailedScans)
    {
        using var scope = api.Services.CreateScope();
        var fileScanService = scope.ServiceProvider.GetRequiredService<IFileScanService>();

        await fileScanService.ScanAsync(fileId, previousFailedScans, CancellationToken.None);
    }

    /// <summary>Runs every removal job that was scheduled.</summary>
    public async Task RemoveOriginalsAsync()
    {
        using var scope = api.Services.CreateScope();
        var fileScanService = scope.ServiceProvider.GetRequiredService<IFileScanService>();

        foreach (var removal in Scheduler.Removals)
        {
            await fileScanService.RemoveOriginalAsync(
                removal.FileId,
                removal.OriginalStorageKey,
                CancellationToken.None);
        }
    }

    public async Task RescheduleForgottenFilesAsync()
    {
        using var scope = api.Services.CreateScope();
        var fileScanService = scope.ServiceProvider.GetRequiredService<IFileScanService>();

        await fileScanService.RescheduleForgottenFilesAsync(CancellationToken.None);
    }

    public async Task<IReadOnlyList<FileScanResult>> GetScanResultsAsync(Guid fileId)
    {
        using var scope = api.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();

        return await dbContext.FileScanResults.Where(result => result.FileId == fileId).ToListAsync();
    }

    public async Task SetUploadTimeAsync(Guid fileId, DateTime uploadedAt)
    {
        using var scope = api.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();

        await dbContext.StoredFiles
            .Where(file => file.Id == fileId)
            .ExecuteUpdateAsync(update => update.SetProperty(file => file.CreatedAt, uploadedAt));
    }

    private static string GetVersionsUrl(Guid productId)
    {
        return $"api/seller/products/{productId}/versions";
    }
}
