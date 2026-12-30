using Devora.Data;
using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devora.Repositories.Categories;

public class CategoryRepository(DevoraDbContext dbContext) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetActiveAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Categories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }
}
