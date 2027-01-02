using Devora.Data;
using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devora.Repositories.Files;

public class StoredFileRepository(DevoraDbContext dbContext) : IStoredFileRepository
{
    private const string PendingScanStatus = "PENDING";

    public async Task<StoredFile?> FindAsync(Guid fileId, CancellationToken cancellationToken)
    {
        return await dbContext.StoredFiles
            .AsNoTracking()
            .SingleOrDefaultAsync(file => file.Id == fileId, cancellationToken);
    }

    public async Task<StoredFile?> GetForUpdateAsync(Guid fileId, CancellationToken cancellationToken)
    {
        return await dbContext.StoredFiles
            .FromSql($"SELECT * FROM stored_files WHERE id = {fileId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
    }

    public void AddScanResult(FileScanResult scanResult)
    {
        dbContext.FileScanResults.Add(scanResult);
    }

    public async Task<int> CountScanResultsAsync(Guid fileId, string result, CancellationToken cancellationToken)
    {
        return await dbContext.FileScanResults
            .CountAsync(
                scanResult => scanResult.FileId == fileId && scanResult.Result == result,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> GetPendingWithoutActivitySinceAsync(
        DateTime inactiveSince,
        CancellationToken cancellationToken)
    {
        return await dbContext.StoredFiles
            .Where(file => file.ScanStatus == PendingScanStatus && file.CreatedAt < inactiveSince)
            .Where(file => !file.FileScanResults.Any(scanResult => scanResult.CreatedAt >= inactiveSince))
            .OrderBy(file => file.CreatedAt)
            .Select(file => file.Id)
            .ToListAsync(cancellationToken);
    }
}
