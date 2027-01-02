using System.Collections.Concurrent;
using Devora.Services.FileScanning;

namespace Devora.IntegrationTests.Infrastructure;

/// <summary>Remembers what was scheduled instead of running it.</summary>
public class RecordingFileScanScheduler : IFileScanScheduler
{
    private readonly ConcurrentQueue<Guid> immediateScans = new();
    private readonly ConcurrentQueue<(Guid FileId, TimeSpan Delay)> delayedScans = new();

    public IReadOnlyCollection<Guid> ImmediateScans => immediateScans;

    public void ScheduleNow(Guid fileId)
    {
        immediateScans.Enqueue(fileId);
    }

    public void ScheduleAfter(Guid fileId, TimeSpan delay)
    {
        delayedScans.Enqueue((fileId, delay));
    }

    public IReadOnlyList<TimeSpan> GetDelays(Guid fileId)
    {
        return delayedScans
            .Where(scan => scan.FileId == fileId)
            .Select(scan => scan.Delay)
            .ToList();
    }
}
