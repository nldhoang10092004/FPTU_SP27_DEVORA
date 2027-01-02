using Devora.Data.Entities;

namespace Devora.Repositories.Files;

public interface IStoredFileRepository
{
    /// <summary>The file, read-only.</summary>
    Task<StoredFile?> FindAsync(Guid fileId, CancellationToken cancellationToken);

    /// <summary>Loads the file and locks the row until the transaction ends.</summary>
    Task<StoredFile?> GetForUpdateAsync(Guid fileId, CancellationToken cancellationToken);

    /// <summary>Prepares a scan result. Results are append-only.</summary>
    void AddScanResult(FileScanResult scanResult);

    Task<int> CountScanResultsAsync(Guid fileId, string result, CancellationToken cancellationToken);

    /// <summary>Files that still wait for a scan although nothing happened to them since the given time.</summary>
    Task<IReadOnlyList<Guid>> GetPendingWithoutActivitySinceAsync(
        DateTime inactiveSince,
        CancellationToken cancellationToken);
}
