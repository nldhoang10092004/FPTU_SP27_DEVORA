using System.Diagnostics.CodeAnalysis;
using Devora.Data.Entities;
using Devora.Repositories.Common;
using Devora.Repositories.ProductVersions;
using Devora.Services.FileScanning;
using Microsoft.Extensions.Logging;

namespace Devora.Services.ProductVersions;

public class ProductVersionService(
    IProductVersionRepository productVersionRepository,
    IUnitOfWork unitOfWork,
    IVersionFileStore versionFileStore,
    IFileScanScheduler fileScanScheduler,
    TimeProvider timeProvider,
    ILogger<ProductVersionService> logger) : IProductVersionService
{
    private const string LabelConstraintName = "uq_product_versions_label";
    private const string ArchivedProductStatus = "ARCHIVED";
    private const string SuspendedProductStatus = "SUSPENDED";

    public async Task<ProductVersionDto> UploadAsync(
        Guid sellerId,
        Guid productId,
        NewVersion newVersion,
        CancellationToken cancellationToken)
    {
        NewVersionValidator.EnsureFilesAreValid(newVersion.Files);
        await EnsureVersionCanBeAddedAsync(sellerId, productId, newVersion.VersionLabel, cancellationToken);

        var storedFiles = await versionFileStore.StoreAsync(sellerId, newVersion.Files, cancellationToken);
        ProductVersion version;

        try
        {
            version = await SaveVersionAsync(sellerId, productId, newVersion, storedFiles, cancellationToken);
        }
        catch
        {
            await versionFileStore.RemoveAsync(storedFiles);
            throw;
        }

        ScheduleScans(storedFiles);

        return ProductVersionMapper.ToDto(version);
    }

    public async Task<IReadOnlyList<ProductVersionDto>> GetVersionsAsync(
        Guid sellerId,
        Guid productId,
        CancellationToken cancellationToken)
    {
        var product = await productVersionRepository.FindProductAsync(productId, cancellationToken);
        EnsureSellerOwnsProduct(product, sellerId);

        var versions = await productVersionRepository.GetByProductAsync(productId, cancellationToken);

        return versions.Select(ProductVersionMapper.ToDto).ToList();
    }

    // An early check, so that a wrong request does not upload hundreds of megabytes first.
    private async Task EnsureVersionCanBeAddedAsync(
        Guid sellerId,
        Guid productId,
        string versionLabel,
        CancellationToken cancellationToken)
    {
        var product = await productVersionRepository.FindProductAsync(productId, cancellationToken);
        EnsureProductAcceptsVersions(product, sellerId);

        if (await productVersionRepository.LabelExistsAsync(productId, versionLabel, cancellationToken))
        {
            throw ProductVersionErrors.LabelExists();
        }
    }

    private async Task<ProductVersion> SaveVersionAsync(
        Guid sellerId,
        Guid productId,
        NewVersion newVersion,
        IReadOnlyList<StoredFile> storedFiles,
        CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        // The product can change while the files are uploaded, so it is checked again under a lock.
        var product = await productVersionRepository.GetProductForUpdateAsync(productId, cancellationToken);
        EnsureProductAcceptsVersions(product, sellerId);

        var version = new ProductVersion
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            VersionLabel = newVersion.VersionLabel,
            Changelog = newVersion.Changelog,
            Status = ProductVersionStatuses.Scanning,
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime,
            Files = storedFiles.ToList()
        };
        productVersionRepository.Add(version);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException exception) when (exception.ConstraintName == LabelConstraintName)
        {
            throw ProductVersionErrors.LabelExists();
        }

        await transaction.CommitAsync(cancellationToken);

        return version;
    }

    private void ScheduleScans(IReadOnlyList<StoredFile> storedFiles)
    {
        foreach (var storedFile in storedFiles)
        {
            try
            {
                fileScanScheduler.ScheduleScan(storedFile.Id, previousFailedScans: 0);
            }
            catch (Exception exception)
            {
                // The version is already saved. The recurring job finds the file and queues it again.
                logger.LogError(exception, "The malware scan of file {FileId} could not be queued", storedFile.Id);
            }
        }
    }

    private static void EnsureSellerOwnsProduct([NotNull] Product? product, Guid sellerId)
    {
        if (product is null || product.SellerId != sellerId)
        {
            throw ProductVersionErrors.ProductNotFound();
        }
    }

    private static void EnsureProductAcceptsVersions(Product? product, Guid sellerId)
    {
        EnsureSellerOwnsProduct(product, sellerId);

        if (product.Status == ArchivedProductStatus || product.Status == SuspendedProductStatus)
        {
            throw ProductVersionErrors.ProductNotEditable();
        }
    }
}
