using ECommerceOrderManagement.AdminPanel.Models;

namespace ECommerceOrderManagement.AdminPanel.Services;

public sealed class OrderService(ApiClient apiClient)
{
    public Task<ApiResult<PagedResult<OrderListItem>>> GetOrdersAsync(int pageNumber, int pageSize, string? searchTerm, OrderStatus? status)
    {
        var url = QueryStringBuilder.Build("api/orders", new Dictionary<string, object?>
        {
            ["PageNumber"] = pageNumber,
            ["PageSize"] = pageSize,
            ["SearchTerm"] = searchTerm,
            ["Status"] = status
        });

        return apiClient.GetAsync<PagedResult<OrderListItem>>(url);
    }

    public Task<ApiResult<OrderDetail>> GetOrderAsync(Guid orderId)
    {
        return apiClient.GetAsync<OrderDetail>($"api/orders/{orderId}");
    }

    public Task<ApiResult> ProcessAsync(Guid orderId) => apiClient.PostAsync($"api/orders/{orderId}/process");

    public Task<ApiResult> ShipAsync(Guid orderId) => apiClient.PostAsync($"api/orders/{orderId}/ship");

    public Task<ApiResult> DeliverAsync(Guid orderId) => apiClient.PostAsync($"api/orders/{orderId}/deliver");

    public Task<ApiResult> CancelAsync(Guid orderId, string reason)
    {
        return apiClient.PostAsync($"api/orders/{orderId}/cancel", new CancelOrderRequest(reason));
    }
}