using SharedDtos.DTOs;

namespace Lab01.Services;

public sealed class ProductService : HttpCrudService<ProductDto>, IProductService
{
	public ProductService(HttpClient httpClient) : base(httpClient, "api/products")
	{
	}
}
