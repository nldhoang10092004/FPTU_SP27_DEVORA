using System.Collections.Concurrent;
using Devora.Services.FileScanning;

namespace Devora.IntegrationTests.Infrastructure;

/// <summary>Remembers what was scheduled instead of running it.</summary>
public class RecordingFileScanScheduler : IFileScanScheduler
{
    private readonly ConcurrentQueue<ScheduledScan> scans = new();
    private readonly ConcurrentQueue<ScheduledRemoval> removals = new();

    public IReadOnlyCollection<ScheduledRemoval> Removals => removals;

    public void ScheduleScan(Guid fileId, int previousFailedScans)
    {
        scans.Enqueue(new ScheduledScan(fileId, previousFailedScans, TimeSpan.Zero));
    }

    public void ScheduleScanAfter(Guid fileId, int previousFailedScans, TimeSpan delay)
    {
        scans.Enqueue(new ScheduledScan(fileId, previousFailedScans, delay));
    }

    public void ScheduleOriginalRemoval(Guid fileId, string originalStorageKey)
    {
        removals.Enqueue(new ScheduledRemoval(fileId, originalStorageKey));
    }

    public IReadOnlyList<ScheduledScan> GetScans(Guid fileId)
    {
        return scans.Where(scan => scan.FileId == fileId).ToList();
    }

    public record ScheduledScan(Guid FileId, int PreviousFailedScans, TimeSpan Delay);

    public record ScheduledRemoval(Guid FileId, string OriginalStorageKey);
}
