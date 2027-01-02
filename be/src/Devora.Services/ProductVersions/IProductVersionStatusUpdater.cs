namespace Devora.Services.ProductVersions;

public interface IProductVersionStatusUpdater
{
    /// <summary>
    /// Recalculates the versions that contain the file after its scan result was saved.
    /// Call it inside the transaction that stores the scan result; the caller saves.
    /// </summary>
    Task UpdateVersionsOfFileAsync(Guid fileId, CancellationToken cancellationToken);
}
