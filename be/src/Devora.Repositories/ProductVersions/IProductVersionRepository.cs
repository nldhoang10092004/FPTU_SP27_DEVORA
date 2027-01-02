using Devora.Data.Entities;

namespace Devora.Repositories.ProductVersions;

public interface IProductVersionRepository
{
    /// <summary>The product that owns the versions, read-only.</summary>
    Task<Product?> FindProductAsync(Guid productId, CancellationToken cancellationToken);

    /// <summary>Loads the product and locks the row until the transaction ends.</summary>
    Task<Product?> GetProductForUpdateAsync(Guid productId, CancellationToken cancellationToken);

    Task<bool> LabelExistsAsync(Guid productId, string versionLabel, CancellationToken cancellationToken);

    /// <summary>Prepares the version together with the files in <see cref="ProductVersion.Files"/>.</summary>
    void Add(ProductVersion version);

    /// <summary>Versions of the product with their files, newest first, read-only.</summary>
    Task<IReadOnlyList<ProductVersion>> GetByProductAsync(Guid productId, CancellationToken cancellationToken);

    /// <summary>Loads and locks the versions that contain the file.</summary>
    Task<IReadOnlyList<ProductVersion>> GetByFileForUpdateAsync(Guid fileId, CancellationToken cancellationToken);

    /// <summary>Scan status of each file of the version, as it is stored now.</summary>
    Task<IReadOnlyList<string>> GetFileScanStatusesAsync(Guid versionId, CancellationToken cancellationToken);
}
