using Devora.Data.Entities;

namespace Devora.Repositories.Categories;

public interface ICategoryRepository
{
    /// <summary>Active categories ordered by name (read-only, not tracked).</summary>
    Task<IReadOnlyList<Category>> GetActiveAsync(CancellationToken cancellationToken);
}
