using Devora.Services.FileScanning;

namespace Devora.Api.BackgroundJobs;

/// <summary>Used when background jobs are off. Files stay PENDING, so they can never be published by mistake.</summary>
public class DisabledFileScanScheduler(ILogger<DisabledFileScanScheduler> logger) : IFileScanScheduler
{
    public void ScheduleNow(Guid fileId)
    {
        LogThatFileStaysPending(fileId);
    }

    public void ScheduleAfter(Guid fileId, TimeSpan delay)
    {
        LogThatFileStaysPending(fileId);
    }

    private void LogThatFileStaysPending(Guid fileId)
    {
        logger.LogWarning("Background jobs are off, so file {FileId} stays PENDING and is not scanned", fileId);
    }
}
