using ECommerceOrderManagement.AdminPanel.Models;

namespace ECommerceOrderManagement.AdminPanel.Services;

public sealed class InventoryService(ApiClient apiClient)
{
    public Task<ApiResult<PagedResult<InventoryItem>>> GetInventoryAsync(int page, int pageSize, string? search, bool? isLowStock, bool? isOutOfStock)
    {
        var url = QueryStringBuilder.Build("api/inventory", new Dictionary<string, object?>
        {
            ["Page"] = page,
            ["PageSize"] = pageSize,
            ["Search"] = search,
            ["IsLowStock"] = isLowStock,
            ["IsOutOfStock"] = isOutOfStock
        });

        return apiClient.GetAsync<PagedResult<InventoryItem>>(url);
    }

    public Task<ApiResult<InventoryItem>> GetByProductIdAsync(Guid productId)
    {
        return apiClient.GetAsync<InventoryItem>($"api/products/{productId}/inventory");
    }

    public Task<ApiResult> CreateAsync(Guid productId, int initialQuantity, int reorderLevel)
    {
        return apiClient.PostAsync($"api/products/{productId}/inventory", new { InitialQuantity = initialQuantity, ReorderLevel = reorderLevel });
    }

    public Task<ApiResult> IncreaseAsync(Guid productId, StockChangeFormModel form)
    {
        return apiClient.PostAsync($"api/products/{productId}/inventory/increase", form);
    }

    public Task<ApiResult> DecreaseAsync(Guid productId, StockChangeFormModel form)
    {
        return apiClient.PostAsync($"api/products/{productId}/inventory/decrease", form);
    }

    public Task<ApiResult> ChangeReorderLevelAsync(Guid productId, int reorderLevel)
    {
        return apiClient.PutAsync($"api/products/{productId}/inventory/reorder-level", new { ReorderLevel = reorderLevel });
    }

    public Task<ApiResult<PagedResult<StockMovement>>> GetMovementsAsync(Guid productId, int page, int pageSize, StockMovementType? type)
    {
        var url = QueryStringBuilder.Build($"api/products/{productId}/inventory/movements", new Dictionary<string, object?>
        {
            ["Page"] = page,
            ["PageSize"] = pageSize,
            ["Type"] = type
        });

        return apiClient.GetAsync<PagedResult<StockMovement>>(url);
    }
}
