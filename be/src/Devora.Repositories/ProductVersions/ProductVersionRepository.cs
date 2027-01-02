using Devora.Data;
using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devora.Repositories.ProductVersions;

public class ProductVersionRepository(DevoraDbContext dbContext) : IProductVersionRepository
{
    public async Task<Product?> FindProductAsync(Guid productId, CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .AsNoTracking()
            .SingleOrDefaultAsync(product => product.Id == productId, cancellationToken);
    }

    public async Task<Product?> GetProductForUpdateAsync(Guid productId, CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .FromSql($"SELECT * FROM products WHERE id = {productId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> LabelExistsAsync(
        Guid productId,
        string versionLabel,
        CancellationToken cancellationToken)
    {
        return await dbContext.ProductVersions
            .AnyAsync(
                version => version.ProductId == productId && version.VersionLabel == versionLabel,
                cancellationToken);
    }

    public void Add(ProductVersion version)
    {
        dbContext.ProductVersions.Add(version);
    }

    public async Task<IReadOnlyList<ProductVersion>> GetByProductAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        return await dbContext.ProductVersions
            .AsNoTracking()
            .Include(version => version.Files)
            .Where(version => version.ProductId == productId)
            .OrderByDescending(version => version.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductVersion>> GetByFileForUpdateAsync(
        Guid fileId,
        CancellationToken cancellationToken)
    {
        return await dbContext.ProductVersions
            .FromSql($"""
                SELECT * FROM product_versions
                WHERE id IN (SELECT version_id FROM product_version_files WHERE file_id = {fileId})
                ORDER BY id
                FOR UPDATE
                """)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetFileScanStatusesAsync(
        Guid versionId,
        CancellationToken cancellationToken)
    {
        return await dbContext.ProductVersions
            .Where(version => version.Id == versionId)
            .SelectMany(version => version.Files)
            .Select(file => file.ScanStatus)
            .ToListAsync(cancellationToken);
    }
}
