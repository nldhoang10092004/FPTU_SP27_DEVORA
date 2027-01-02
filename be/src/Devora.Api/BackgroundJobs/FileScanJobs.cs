using Devora.Services.FileScanning;
using Hangfire;

namespace Devora.Api.BackgroundJobs;

/// <summary>
/// Entry points that Hangfire calls. A failed scan is retried by the service itself;
/// the automatic retries here cover unexpected errors, such as an unreachable database.
/// </summary>
public class FileScanJobs(IFileScanService fileScanService)
{
    private const int RetriesAfterUnexpectedError = 5;

    // Spread over several hours. After that, Hangfire keeps the job in its list of failed jobs.
    private const int RetriesOfRemoval = 10;

    [AutomaticRetry(Attempts = RetriesAfterUnexpectedError)]
    public Task ScanAsync(Guid fileId, int previousFailedScans, CancellationToken cancellationToken)
    {
        return fileScanService.ScanAsync(fileId, previousFailedScans, cancellationToken);
    }

    [AutomaticRetry(Attempts = RetriesOfRemoval)]
    public Task RemoveOriginalAsync(Guid fileId, string originalStorageKey, CancellationToken cancellationToken)
    {
        return fileScanService.RemoveOriginalAsync(fileId, originalStorageKey, cancellationToken);
    }

    // No retries: the job runs again on its schedule.
    [AutomaticRetry(Attempts = 0)]
    public Task RescheduleForgottenFilesAsync(CancellationToken cancellationToken)
    {
        return fileScanService.RescheduleForgottenFilesAsync(cancellationToken);
    }
}
