using Devora.Services.Categories;
using Microsoft.AspNetCore.Mvc;

namespace Devora.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetCategories(CancellationToken cancellationToken)
    {
        return Ok(await categoryService.GetActiveCategoriesAsync(cancellationToken));
    }
}
