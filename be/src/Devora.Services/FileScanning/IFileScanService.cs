namespace Devora.Services.FileScanning;

public interface IFileScanService
{
    /// <summary>
    /// Scans one PENDING file and stores the result. Calling it again for a finished file changes nothing,
    /// so a repeated background job is harmless.
    /// </summary>
    Task ScanAsync(Guid fileId, CancellationToken cancellationToken);

    /// <summary>Queues files again whose background job was lost, for example after a crash.</summary>
    Task RescheduleForgottenFilesAsync(CancellationToken cancellationToken);
}
