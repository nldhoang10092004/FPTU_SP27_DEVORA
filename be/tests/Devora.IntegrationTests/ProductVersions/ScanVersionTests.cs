using System.Net;
using Devora.IntegrationTests.Infrastructure;
using Devora.Services.FileScanning;
using Devora.Services.ProductVersions;

namespace Devora.IntegrationTests.ProductVersions;

[Collection(ApiCollection.Name)]
public sealed class ScanVersionTests(DevoraApiFactory factory) : IDisposable
{
    private readonly ProductVersionApi api = new(factory);

    public void Dispose()
    {
        api.Dispose();
    }

    [Fact]
    public async Task Version_is_ready_only_when_every_file_is_clean()
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, "first", "second");

        await api.ScanAsync(version.Files[0].Id);
        var versionAfterFirstScan = await api.GetOnlyVersionAsync(productId);
        await api.ScanAsync(version.Files[1].Id);
        var versionAfterSecondScan = await api.GetOnlyVersionAsync(productId);

        Assert.Equal(ProductVersionStatuses.Scanning, versionAfterFirstScan.Status);
        Assert.Equal(ProductVersionStatuses.Ready, versionAfterSecondScan.Status);
    }

    [Fact]
    public async Task Files_scanned_at_the_same_time_still_make_the_version_ready()
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, "1", "2", "3", "4", "5");

        await Task.WhenAll(version.Files.Select(file => api.ScanAsync(file.Id)));

        Assert.Equal(ProductVersionStatuses.Ready, (await api.GetOnlyVersionAsync(productId)).Status);
    }

    [Fact]
    public async Task Infected_file_is_quarantined_and_the_version_stays_rejected()
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, FakeMalwareScanner.InfectedContent, "clean");
        var infectedFile = version.Files.Single(file => file.FileName == "file-0.zip");
        var cleanFile = version.Files.Single(file => file.FileName == "file-1.zip");

        await api.ScanAsync(infectedFile.Id);
        await api.ScanAsync(cleanFile.Id);
        await api.RemoveOriginalsAsync();

        var scannedVersion = await api.GetOnlyVersionAsync(productId);
        var scanResult = Assert.Single(await api.GetScanResultsAsync(infectedFile.Id));
        Assert.Equal(ProductVersionStatuses.Rejected, scannedVersion.Status);
        Assert.Equal(
            FileScanStatuses.Infected,
            scannedVersion.Files.Single(file => file.Id == infectedFile.Id).ScanStatus);
        Assert.Equal("Synthetic.Test", scanResult.Signature);
        Assert.Equal(2, api.Storage.Keys.Count);
        Assert.Contains($"Private/quarantine/{infectedFile.Id:N}", api.Storage.Keys);
    }

    [Fact]
    public async Task Removal_of_an_infected_original_is_repeated_after_a_storage_error()
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, FakeMalwareScanner.InfectedContent);
        var fileId = version.Files[0].Id;
        api.Storage.IsDeletingBroken = true;
        await api.ScanAsync(fileId);
        await Assert.ThrowsAsync<IOException>(api.RemoveOriginalsAsync);

        api.Storage.IsDeletingBroken = false;
        await api.RemoveOriginalsAsync();
        await api.RemoveOriginalsAsync();

        Assert.Equal($"Private/quarantine/{fileId:N}", Assert.Single(api.Storage.Keys));
        Assert.Equal(ProductVersionStatuses.Rejected, (await api.GetOnlyVersionAsync(productId)).Status);
        Assert.Single(await api.GetScanResultsAsync(fileId));
    }

    [Fact]
    public async Task Original_is_not_removed_while_the_file_still_uses_it()
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, "content");
        var storageKey = Assert.Single(api.Storage.Keys).Replace("Private/", string.Empty);

        api.Scheduler.ScheduleOriginalRemoval(version.Files[0].Id, storageKey);
        await api.RemoveOriginalsAsync();

        Assert.Single(api.Storage.Keys);
    }

    [Fact]
    public async Task Duplicate_jobs_of_one_attempt_count_as_one_failure()
    {
        api.Scanner.IsOffline = true;
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, "content");
        var fileId = version.Files[0].Id;

        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => api.ScanAsync(fileId, previousFailedScans: 0)));

        Assert.Single(await api.GetScanResultsAsync(fileId));
        var retry = Assert.Single(api.Scheduler.GetScans(fileId), scan => scan.Delay > TimeSpan.Zero);
        Assert.Equal(TimeSpan.FromMinutes(1), retry.Delay);

        api.Scanner.IsOffline = false;
        await api.ScanAsync(fileId);

        Assert.Equal(ProductVersionStatuses.Ready, (await api.GetOnlyVersionAsync(productId)).Status);
    }

    [Fact]
    public async Task Offline_scanner_leads_to_five_retries_and_never_to_a_clean_file()
    {
        api.Scanner.IsOffline = true;
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, "content");
        var fileId = version.Files[0].Id;

        for (var failedScans = 1; failedScans <= FileScanRetryPolicy.MaxRetries; failedScans++)
        {
            await api.ScanAsync(fileId);
            var waitingVersion = await api.GetOnlyVersionAsync(productId);

            Assert.Equal(FileScanStatuses.Pending, waitingVersion.Files[0].ScanStatus);
            Assert.Equal(failedScans, api.Scheduler.GetScans(fileId).Last().PreviousFailedScans);
        }

        await api.ScanAsync(fileId);

        var blockedVersion = await api.GetOnlyVersionAsync(productId);
        Assert.Equal(FileScanStatuses.Error, blockedVersion.Files[0].ScanStatus);
        Assert.Equal(ProductVersionStatuses.Scanning, blockedVersion.Status);
        Assert.Equal(FileScanRetryPolicy.MaxRetries + 1, api.Scheduler.GetScans(fileId).Count);
    }

    [Fact]
    public async Task Scan_succeeds_when_the_scanner_is_back()
    {
        api.Scanner.IsOffline = true;
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, "content");
        await api.ScanAsync(version.Files[0].Id);

        api.Scanner.IsOffline = false;
        await api.ScanAsync(version.Files[0].Id);

        Assert.Equal(ProductVersionStatuses.Ready, (await api.GetOnlyVersionAsync(productId)).Status);
    }

    [Theory]
    [InlineData("clean")]
    [InlineData(FakeMalwareScanner.InfectedContent)]
    public async Task Repeated_and_parallel_jobs_store_one_result(string content)
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, content);
        var fileId = version.Files[0].Id;

        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => ScanIgnoringStorageRaceAsync(fileId)));
        await api.ScanAsync(fileId);
        await api.RemoveOriginalsAsync();

        Assert.Single(await api.GetScanResultsAsync(fileId));
        Assert.Single(api.Storage.Keys);
    }

    [Fact]
    public async Task Only_forgotten_files_are_queued_again()
    {
        var productId = await api.SignInAsSellerWithProductAsync();
        var version = await api.UploadVersionAsync(productId, "forgotten", "recent");
        var forgottenFileId = version.Files[0].Id;
        var recentFileId = version.Files[1].Id;
        await api.SetUploadTimeAsync(forgottenFileId, DateTime.UtcNow.AddHours(-1));

        await api.RescheduleForgottenFilesAsync();

        Assert.Equal(2, api.Scheduler.GetScans(forgottenFileId).Count);
        Assert.Single(api.Scheduler.GetScans(recentFileId));
    }

    [Fact]
    public async Task Hangfire_scans_an_uploaded_version()
    {
        using var apiWithJobs = new ProductVersionApi(factory, runBackgroundJobs: true);
        var productId = await apiWithJobs.SignInAsSellerWithProductAsync();
        await apiWithJobs.UploadVersionAsync(productId, "content");

        var status = await WaitForScanAsync(apiWithJobs, productId);

        Assert.Equal(ProductVersionStatuses.Ready, status);
    }

    [Fact]
    public async Task Hangfire_removes_the_original_of_an_infected_file()
    {
        using var apiWithJobs = new ProductVersionApi(factory, runBackgroundJobs: true);
        var productId = await apiWithJobs.SignInAsSellerWithProductAsync();
        await apiWithJobs.UploadVersionAsync(productId, FakeMalwareScanner.InfectedContent);

        var status = await WaitForScanAsync(apiWithJobs, productId);
        await WaitForSingleObjectAsync(apiWithJobs.Storage);

        Assert.Equal(ProductVersionStatuses.Rejected, status);
        Assert.StartsWith("Private/quarantine/", Assert.Single(apiWithJobs.Storage.Keys));
    }

    [Theory]
    [InlineData(false, "Healthy")]
    [InlineData(true, "Degraded")]
    public async Task Readiness_shows_the_scanner_without_stopping_the_api(bool isOffline, string expectedStatus)
    {
        using var apiWithJobs = new ProductVersionApi(factory, runBackgroundJobs: true);
        apiWithJobs.Scanner.IsOffline = isOffline;

        var response = await apiWithJobs.GetReadinessAsync();

        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains($"\"malware-scanner\":\"{expectedStatus}\"", body);
    }

    // A parallel job may find the original object already moved. Hangfire repeats such a job later.
    private async Task ScanIgnoringStorageRaceAsync(Guid fileId)
    {
        try
        {
            await api.ScanAsync(fileId);
        }
        catch (FileNotFoundException)
        {
        }
    }

    private static async Task WaitForSingleObjectAsync(InMemoryObjectStorage storage)
    {
        var deadline = DateTime.UtcNow.AddSeconds(40);

        while (storage.Keys.Count > 1 && DateTime.UtcNow < deadline)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(500));
        }
    }

    private static async Task<string> WaitForScanAsync(ProductVersionApi api, Guid productId)
    {
        var deadline = DateTime.UtcNow.AddSeconds(40);
        var status = ProductVersionStatuses.Scanning;

        while (status == ProductVersionStatuses.Scanning && DateTime.UtcNow < deadline)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(500));
            status = (await api.GetOnlyVersionAsync(productId)).Status;
        }

        return status;
    }
}
