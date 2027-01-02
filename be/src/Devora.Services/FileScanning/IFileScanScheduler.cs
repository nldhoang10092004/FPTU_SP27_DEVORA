namespace Devora.Services.FileScanning;

/// <summary>Puts scans into the background queue.</summary>
public interface IFileScanScheduler
{
    void ScheduleNow(Guid fileId);

    void ScheduleAfter(Guid fileId, TimeSpan delay);
}
