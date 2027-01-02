using Devora.Data.Entities;

namespace Devora.Services.ProductVersions;

public interface IVersionFileStore
{
    /// <summary>Puts the files into private storage. If one fails, the files stored before it are removed.</summary>
    /// <returns>New PENDING file records, not saved to the database yet.</returns>
    Task<IReadOnlyList<StoredFile>> StoreAsync(
        Guid uploaderId,
        IReadOnlyList<NewVersionFile> files,
        CancellationToken cancellationToken);

    /// <summary>Removes stored objects whose records were never saved. Failures are only logged.</summary>
    Task RemoveAsync(IReadOnlyCollection<StoredFile> files);
}
