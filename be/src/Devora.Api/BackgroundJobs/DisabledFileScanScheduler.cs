using Devora.Services.FileScanning;

namespace Devora.Api.BackgroundJobs;

/// <summary>Used when background jobs are off. Files stay PENDING, so they can never be published by mistake.</summary>
public class DisabledFileScanScheduler(ILogger<DisabledFileScanScheduler> logger) : IFileScanScheduler
{
    public void ScheduleScan(Guid fileId, int previousFailedScans)
    {
        LogThatFileStaysPending(fileId);
    }

    public void ScheduleScanAfter(Guid fileId, int previousFailedScans, TimeSpan delay)
    {
        LogThatFileStaysPending(fileId);
    }

    public void ScheduleOriginalRemoval(Guid fileId, string originalStorageKey)
    {
        logger.LogWarning("Background jobs are off, so the original of infected file {FileId} is not removed", fileId);
    }

    private void LogThatFileStaysPending(Guid fileId)
    {
        logger.LogWarning("Background jobs are off, so file {FileId} stays PENDING and is not scanned", fileId);
    }
}
