using ECommerceOrderManagement.AdminPanel.Models;

namespace ECommerceOrderManagement.AdminPanel.Services;

public sealed class CatalogService(ApiClient apiClient)
{

    public Task<ApiResult<PagedResult<ProductListItem>>> GetProductsAsync(int pageNumber, int pageSize, string? searchTerm, Guid? categoryId, Guid? brandId)
    {
        var url = QueryStringBuilder.Build("api/products", new Dictionary<string, object?>
        {
            ["PageNumber"] = pageNumber,
            ["PageSize"] = pageSize,
            ["SearchTerm"] = searchTerm,
            ["CategoryId"] = categoryId,
            ["BrandId"] = brandId
        });

        return apiClient.GetAsync<PagedResult<ProductListItem>>(url);
    }

    public Task<ApiResult<ProductDetail>> GetProductAsync(Guid productId)
    {
        return apiClient.GetAsync<ProductDetail>($"api/products/{productId}");
    }

    public Task<ApiResult<CreatedResponse>> CreateProductAsync(ProductFormModel form)
    {
        return apiClient.PostAsync<CreatedResponse>("api/products", ToProductRequest(form));
    }

    public Task<ApiResult> UpdateProductAsync(Guid productId, ProductFormModel form)
    {
        return apiClient.PutAsync($"api/products/{productId}", ToProductRequest(form));
    }

    public Task<ApiResult> DeleteProductAsync(Guid productId)
    {
        return apiClient.DeleteAsync($"api/products/{productId}");
    }

    public Task<ApiResult<List<CategoryItem>>> GetCategoriesAsync()
    {
        return apiClient.GetAsync<List<CategoryItem>>("api/categories");
    }

    public Task<ApiResult<CategoryItem>> GetCategoryAsync(Guid categoryId)
    {
        return apiClient.GetAsync<CategoryItem>($"api/categories/{categoryId}");
    }

    public Task<ApiResult<CreatedResponse>> CreateCategoryAsync(CategoryFormModel form)
    {
        return apiClient.PostAsync<CreatedResponse>("api/categories", form);
    }

    public Task<ApiResult> UpdateCategoryAsync(Guid categoryId, CategoryFormModel form)
    {
        return apiClient.PutAsync($"api/categories/{categoryId}", form);
    }

    public Task<ApiResult> DeleteCategoryAsync(Guid categoryId)
    {
        return apiClient.DeleteAsync($"api/categories/{categoryId}");
    }

    public Task<ApiResult<List<BrandItem>>> GetBrandsAsync()
    {
        return apiClient.GetAsync<List<BrandItem>>("api/brands");
    }

    public Task<ApiResult<BrandItem>> GetBrandAsync(Guid brandId)
    {
        return apiClient.GetAsync<BrandItem>($"api/brands/{brandId}");
    }

    public Task<ApiResult<CreatedResponse>> CreateBrandAsync(BrandFormModel form)
    {
        return apiClient.PostAsync<CreatedResponse>("api/brands", form);
    }

    public Task<ApiResult> UpdateBrandAsync(Guid brandId, BrandFormModel form)
    {
        return apiClient.PutAsync($"api/brands/{brandId}", form);
    }

    public Task<ApiResult> DeleteBrandAsync(Guid brandId)
    {
        return apiClient.DeleteAsync($"api/brands/{brandId}");
    }

    private static object ToProductRequest(ProductFormModel form) => new
    {
        form.Name,
        form.Slug,
        form.Sku,
        form.PriceAmount,
        Currency = form.Currency.ToUpperInvariant(),
        form.CategoryId,
        form.BrandId,
        form.Description,
        form.MainImageUrl
    };
}