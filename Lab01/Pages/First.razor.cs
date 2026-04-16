using Lab01.Services;
using Microsoft.AspNetCore.Components;
using SharedDtos.DTOs;

namespace Lab01.Pages;

public partial class First
{
    private int _selectedCategoryId;
    private int selectedCategoryId
    {
        get => _selectedCategoryId;
        set
        {
            if (_selectedCategoryId == value)
            {
                return;
            }

            _selectedCategoryId = value;
        }
    }

    [Inject] private IProductService ProductService { get; set; } = default!;
    [Inject] private ICategoryService CategoryService { get; set; } = default!;
    [Inject] private NavigationManager NavigationManager { get; set; } = default!;

    private IEnumerable<CategoryDto> categories = [];
    private IEnumerable<ProductDto> products = [];

    private CategoryDto? SelectedCategory => categories.FirstOrDefault(c => c.Id == selectedCategoryId);

    private IEnumerable<ProductDto> FilteredProducts => selectedCategoryId == 0
        ? products
        : products.Where(p => p.CategoryId == selectedCategoryId);

    protected override async Task OnInitializedAsync()
    {
        categories = await CategoryService.GetAllAsync();
        products = await ProductService.GetAllAsync();

        selectedCategoryId = 0;
    }

    private void NavigateToDetails(int productId)
    {
        NavigationManager.NavigateTo($"/products/{productId}");
    }

    private async Task DeleteProductAsync(int productId)
    {
        var isDeleted = await ProductService.DeleteAsync(productId);
        if (!isDeleted)
        {
            return;
        }

        products = products.Where(p => p.Id != productId).ToList();
    }
}
