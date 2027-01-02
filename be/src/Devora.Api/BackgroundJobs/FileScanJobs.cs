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

    [AutomaticRetry(Attempts = RetriesAfterUnexpectedError)]
    public Task ScanAsync(Guid fileId, CancellationToken cancellationToken)
    {
        return fileScanService.ScanAsync(fileId, cancellationToken);
    }

    // No retries: the job runs again on its schedule.
    [AutomaticRetry(Attempts = 0)]
    public Task RescheduleForgottenFilesAsync(CancellationToken cancellationToken)
    {
        return fileScanService.RescheduleForgottenFilesAsync(cancellationToken);
    }
}
