namespace Devora.Services.FileScanning;

public interface IFileScanService
{
    /// <summary>
    /// Scans one PENDING file and stores the result. Calling it again for a finished file changes nothing,
    /// so a repeated background job is harmless.
    /// </summary>
    /// <param name="fileId">File to scan.</param>
    /// <param name="previousFailedScans">
    /// Number of failed scans before this one. When two jobs run for the same attempt, only one failure is counted.
    /// </param>
    /// <param name="cancellationToken">Cancelled when the server stops.</param>
    Task ScanAsync(Guid fileId, int previousFailedScans, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the original object of a file that was moved to quarantine. Does nothing while the file still uses it.
    /// Can be repeated until the storage has deleted the object.
    /// </summary>
    Task RemoveOriginalAsync(Guid fileId, string originalStorageKey, CancellationToken cancellationToken);

    /// <summary>Queues files again whose background job was lost, for example after a crash.</summary>
    Task RescheduleForgottenFilesAsync(CancellationToken cancellationToken);
}
