using Devora.Services.FileScanning;
using Hangfire;

namespace Devora.Api.BackgroundJobs;

public class HangfireFileScanScheduler(IBackgroundJobClient backgroundJobClient) : IFileScanScheduler
{
    // Hangfire replaces CancellationToken.None with a token that is cancelled when the server stops.
    public void ScheduleNow(Guid fileId)
    {
        backgroundJobClient.Enqueue<FileScanJobs>(jobs => jobs.ScanAsync(fileId, CancellationToken.None));
    }

    public void ScheduleAfter(Guid fileId, TimeSpan delay)
    {
        backgroundJobClient.Schedule<FileScanJobs>(jobs => jobs.ScanAsync(fileId, CancellationToken.None), delay);
    }
}
