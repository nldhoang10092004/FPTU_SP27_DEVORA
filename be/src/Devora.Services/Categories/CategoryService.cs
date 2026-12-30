using Devora.Repositories.Categories;

namespace Devora.Services.Categories;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetActiveCategoriesAsync(CancellationToken cancellationToken)
    {
        var categories = await categoryRepository.GetActiveAsync(cancellationToken);

        return categories
            .Select(category => new CategoryDto(category.Id, category.Name, category.Slug))
            .ToList();
    }
}
