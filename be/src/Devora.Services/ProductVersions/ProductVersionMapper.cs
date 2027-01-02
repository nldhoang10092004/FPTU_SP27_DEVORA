using Devora.Data.Entities;

namespace Devora.Services.ProductVersions;

public static class ProductVersionMapper
{
    public static ProductVersionDto ToDto(ProductVersion version)
    {
        var files = version.Files
            .OrderBy(file => file.FileName)
            .Select(ToFileDto)
            .ToList();

        return new ProductVersionDto(
            version.Id,
            version.VersionLabel,
            version.Changelog,
            version.Status,
            version.CreatedAt,
            files);
    }

    private static ProductVersionFileDto ToFileDto(StoredFile file)
    {
        return new ProductVersionFileDto(
            file.Id,
            file.FileName,
            file.SizeBytes,
            file.Sha256,
            file.ScanStatus,
            file.ScannedAt);
    }
}
