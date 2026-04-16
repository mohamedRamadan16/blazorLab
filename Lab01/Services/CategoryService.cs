using SharedDtos.DTOs;

namespace Lab01.Services;

public sealed class CategoryService : HttpCrudService<CategoryDto>, ICategoryService
{
	public CategoryService(HttpClient httpClient) : base(httpClient, "api/categories")
	{
	}
}
