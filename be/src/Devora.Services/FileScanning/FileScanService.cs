using Devora.Data.Entities;
using Devora.Repositories.Common;
using Devora.Repositories.Files;
using Devora.Services.ProductVersions;
using Devora.Services.Storage;
using Microsoft.Extensions.Logging;

namespace Devora.Services.FileScanning;

/// <summary>UC-045: scan an uploaded file. Fail closed: only a clear "clean" answer makes a file CLEAN.</summary>
public class FileScanService(
    IStoredFileRepository storedFileRepository,
    IUnitOfWork unitOfWork,
    IObjectStorage objectStorage,
    IMalwareScanner malwareScanner,
    IFileScanScheduler fileScanScheduler,
    IProductVersionStatusUpdater productVersionStatusUpdater,
    TimeProvider timeProvider,
    ILogger<FileScanService> logger) : IFileScanService
{
    private const int MaxSignatureLength = 255;

    // Longer than the longest retry delay, so that a file that waits for its retry is not queued twice.
    private static readonly TimeSpan ForgottenAfter = TimeSpan.FromMinutes(30);

    public async Task ScanAsync(Guid fileId, CancellationToken cancellationToken)
    {
        var file = await storedFileRepository.FindAsync(fileId, cancellationToken);

        if (file is null || file.ScanStatus != FileScanStatuses.Pending)
        {
            return;
        }

        // Scanning can take minutes, so it runs before the transaction and holds no database lock.
        var verdict = await TryScanContentAsync(file, cancellationToken);

        if (verdict is null)
        {
            await StoreFailedScanAsync(file.Id, cancellationToken);
        }
        else if (verdict.IsInfected)
        {
            await StoreInfectedFileAsync(file, verdict, cancellationToken);
        }
        else
        {
            await StoreCleanFileAsync(file.Id, cancellationToken);
        }
    }

    public async Task RescheduleForgottenFilesAsync(CancellationToken cancellationToken)
    {
        var inactiveSince = timeProvider.GetUtcNow().UtcDateTime - ForgottenAfter;
        var fileIds = await storedFileRepository.GetPendingWithoutActivitySinceAsync(inactiveSince, cancellationToken);

        foreach (var fileId in fileIds)
        {
            logger.LogWarning("File {FileId} waited too long for its malware scan and is queued again", fileId);
            fileScanScheduler.ScheduleNow(fileId);
        }
    }

    /// <returns>The verdict, or null when the scan failed for any reason.</returns>
    private async Task<MalwareScanVerdict?> TryScanContentAsync(StoredFile file, CancellationToken cancellationToken)
    {
        try
        {
            await using var content = await objectStorage.OpenReadAsync(
                StorageArea.Private,
                file.StorageKey,
                cancellationToken);

            return await malwareScanner.ScanAsync(content, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "The malware scan of file {FileId} failed", file.Id);
            return null;
        }
    }

    private async Task StoreCleanFileAsync(Guid fileId, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var file = await LockPendingFileAsync(fileId, cancellationToken);

        if (file is null)
        {
            return;
        }

        AddScanResult(fileId, FileScanStatuses.Clean, signature: null);
        await FinishScanAsync(file, FileScanStatuses.Clean, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task StoreInfectedFileAsync(
        StoredFile scannedFile,
        MalwareScanVerdict verdict,
        CancellationToken cancellationToken)
    {
        // Copy first and delete last: whatever fails in between, the stored key always points to an object.
        var originalKey = scannedFile.StorageKey;
        var quarantineKey = $"{StorageFolders.Quarantine}/{scannedFile.Id:N}";
        await objectStorage.CopyAsync(StorageArea.Private, originalKey, quarantineKey, cancellationToken);

        await using (var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken))
        {
            var file = await LockPendingFileAsync(scannedFile.Id, cancellationToken);

            if (file is null)
            {
                return;
            }

            file.StorageKey = quarantineKey;
            AddScanResult(file.Id, FileScanStatuses.Infected, verdict.Signature);
            await FinishScanAsync(file, FileScanStatuses.Infected, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        logger.LogWarning(
            "File {FileId} is infected with {Signature} and was moved to quarantine",
            scannedFile.Id,
            verdict.Signature);
        await objectStorage.DeleteAsync(StorageArea.Private, originalKey, cancellationToken);
    }

    private async Task StoreFailedScanAsync(Guid fileId, CancellationToken cancellationToken)
    {
        TimeSpan? delayBeforeNextTry;

        await using (var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken))
        {
            var file = await LockPendingFileAsync(fileId, cancellationToken);

            if (file is null)
            {
                return;
            }

            AddScanResult(fileId, FileScanStatuses.Error, signature: null);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var failedScans = await storedFileRepository.CountScanResultsAsync(
                fileId,
                FileScanStatuses.Error,
                cancellationToken);
            delayBeforeNextTry = FileScanRetryPolicy.GetDelayBeforeNextTry(failedScans);

            if (delayBeforeNextTry is null)
            {
                await FinishScanAsync(file, FileScanStatuses.Error, cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }

        if (delayBeforeNextTry is null)
        {
            logger.LogError("File {FileId} could not be scanned after every retry and stays blocked", fileId);
        }
        else
        {
            fileScanScheduler.ScheduleAfter(fileId, delayBeforeNextTry.Value);
        }
    }

    /// <returns>The locked file, or null when another job finished it in the meantime.</returns>
    private async Task<StoredFile?> LockPendingFileAsync(Guid fileId, CancellationToken cancellationToken)
    {
        var file = await storedFileRepository.GetForUpdateAsync(fileId, cancellationToken);

        if (file is null || file.ScanStatus != FileScanStatuses.Pending)
        {
            return null;
        }

        return file;
    }

    private void AddScanResult(Guid fileId, string result, string? signature)
    {
        storedFileRepository.AddScanResult(new FileScanResult
        {
            Id = Guid.NewGuid(),
            FileId = fileId,
            Engine = malwareScanner.EngineName,
            Result = result,
            Signature = ShortenSignature(signature),
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime
        });
    }

    private async Task FinishScanAsync(StoredFile file, string scanStatus, CancellationToken cancellationToken)
    {
        file.ScanStatus = scanStatus;
        file.ScannedAt = timeProvider.GetUtcNow().UtcDateTime;

        // Saved first, because the version status is calculated from the stored status of all its files.
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await productVersionStatusUpdater.UpdateVersionsOfFileAsync(file.Id, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static string? ShortenSignature(string? signature)
    {
        if (signature is null || signature.Length <= MaxSignatureLength)
        {
            return signature;
        }

        return signature.Substring(0, MaxSignatureLength);
    }
}
