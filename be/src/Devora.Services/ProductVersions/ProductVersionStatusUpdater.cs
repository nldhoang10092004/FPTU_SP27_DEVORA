using Devora.Repositories.ProductVersions;
using Devora.Services.FileScanning;

namespace Devora.Services.ProductVersions;

public class ProductVersionStatusUpdater(IProductVersionRepository productVersionRepository)
    : IProductVersionStatusUpdater
{
    public async Task UpdateVersionsOfFileAsync(Guid fileId, CancellationToken cancellationToken)
    {
        // The lock makes jobs for two files of one version wait for each other.
        // Without it, both could see the other file as PENDING and the version would never become READY.
        var versions = await productVersionRepository.GetByFileForUpdateAsync(fileId, cancellationToken);

        foreach (var version in versions)
        {
            // READY and REJECTED are final: a changed file needs a new version.
            if (version.Status != ProductVersionStatuses.Scanning)
            {
                continue;
            }

            var scanStatuses = await productVersionRepository.GetFileScanStatusesAsync(version.Id, cancellationToken);
            version.Status = CalculateStatus(scanStatuses);
        }
    }

    private static string CalculateStatus(IReadOnlyList<string> scanStatuses)
    {
        if (scanStatuses.Contains(FileScanStatuses.Infected))
        {
            return ProductVersionStatuses.Rejected;
        }

        if (scanStatuses.Count > 0 && scanStatuses.All(scanStatus => scanStatus == FileScanStatuses.Clean))
        {
            return ProductVersionStatuses.Ready;
        }

        return ProductVersionStatuses.Scanning;
    }
}
