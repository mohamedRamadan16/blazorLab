using Lab01.Services;
using Microsoft.AspNetCore.Components;
using SharedDtos.DTOs;

namespace Lab01.Pages;

public partial class ProductDetails
{
    [Inject] private IProductService ProductService { get; set; } = default!;
    [Inject] private ICategoryService CategoryService { get; set; } = default!;

    [Parameter] public int Id { get; set; }

    private ProductDto? product;
    private ProductDto editableProduct = new();
    private IEnumerable<CategoryDto> categories = [];
    private string? statusMessage;

    protected override async Task OnParametersSetAsync()
    {
        categories = await CategoryService.GetAllAsync();
        product = await ProductService.GetByIdAsync(Id);

        if (product is not null)
        {
            editableProduct = CloneProduct(product);
        }
    }

    private async Task SaveProduct()
    {
        if (product is null)
        {
            return;
        }

        editableProduct.Id = product.Id;
        var isUpdated = await ProductService.UpdateAsync(editableProduct.Id, editableProduct);

        statusMessage = isUpdated ? "Product updated successfully." : "Update failed.";

        if (isUpdated)
        {
            product = await ProductService.GetByIdAsync(product.Id);
            if (product is not null)
            {
                editableProduct = CloneProduct(product);
            }
        }
    }

    private static ProductDto CloneProduct(ProductDto source)
    {
        return new ProductDto
        {
            Id = source.Id,
            Name = source.Name,
            Price = source.Price,
            ImageUrl = source.ImageUrl,
            CategoryId = source.CategoryId
        };
    }
}
