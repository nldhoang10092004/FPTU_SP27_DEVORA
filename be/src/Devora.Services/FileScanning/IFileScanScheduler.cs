namespace Devora.Services.FileScanning;

/// <summary>Puts the work of <see cref="IFileScanService"/> into the background queue.</summary>
public interface IFileScanScheduler
{
    /// <param name="fileId">File to scan.</param>
    /// <param name="previousFailedScans">Number of failed scans before this one. Identifies the attempt.</param>
    void ScheduleScan(Guid fileId, int previousFailedScans);

    void ScheduleScanAfter(Guid fileId, int previousFailedScans, TimeSpan delay);

    /// <summary>Queues the removal of an infected file from the place where it was uploaded.</summary>
    void ScheduleOriginalRemoval(Guid fileId, string originalStorageKey);
}
