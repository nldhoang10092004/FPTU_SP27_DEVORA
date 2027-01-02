using Devora.Services.FileScanning;
using Hangfire;

namespace Devora.Api.BackgroundJobs;

public class HangfireFileScanScheduler(IBackgroundJobClient backgroundJobClient) : IFileScanScheduler
{
    // Hangfire replaces CancellationToken.None with a token that is cancelled when the server stops.
    public void ScheduleScan(Guid fileId, int previousFailedScans)
    {
        backgroundJobClient.Enqueue<FileScanJobs>(
            jobs => jobs.ScanAsync(fileId, previousFailedScans, CancellationToken.None));
    }

    public void ScheduleScanAfter(Guid fileId, int previousFailedScans, TimeSpan delay)
    {
        backgroundJobClient.Schedule<FileScanJobs>(
            jobs => jobs.ScanAsync(fileId, previousFailedScans, CancellationToken.None),
            delay);
    }

    public void ScheduleOriginalRemoval(Guid fileId, string originalStorageKey)
    {
        backgroundJobClient.Enqueue<FileScanJobs>(
            jobs => jobs.RemoveOriginalAsync(fileId, originalStorageKey, CancellationToken.None));
    }
}
