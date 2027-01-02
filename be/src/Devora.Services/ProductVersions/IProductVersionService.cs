namespace Devora.Services.ProductVersions;

public interface IProductVersionService
{
    /// <summary>UC-028: stores the files, creates the version as SCANNING and queues the malware scans.</summary>
    /// <exception cref="Common.BusinessException">The input is invalid or the product cannot get this version.</exception>
    Task<ProductVersionDto> UploadAsync(
        Guid sellerId,
        Guid productId,
        NewVersion newVersion,
        CancellationToken cancellationToken);

    /// <summary>Versions of the seller's own product with the scan status of each file, newest first.</summary>
    Task<IReadOnlyList<ProductVersionDto>> GetVersionsAsync(
        Guid sellerId,
        Guid productId,
        CancellationToken cancellationToken);
}
