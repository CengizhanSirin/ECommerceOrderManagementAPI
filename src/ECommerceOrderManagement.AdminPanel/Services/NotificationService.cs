using ECommerceOrderManagement.AdminPanel.Models;

namespace ECommerceOrderManagement.AdminPanel.Services;

public sealed class NotificationService(ApiClient apiClient)
{
    public Task<ApiResult<PagedResult<FailedNotificationItem>>> GetFailedAsync(FailedNotificationStatus? status, int pageNumber, int pageSize)
    {
        var url = QueryStringBuilder.Build("api/notifications/failed", new Dictionary<string, object?>
        {
            ["Status"] = status,
            ["PageNumber"] = pageNumber,
            ["PageSize"] = pageSize
        });

        return apiClient.GetAsync<PagedResult<FailedNotificationItem>>(url);
    }

    public Task<ApiResult> RetryAsync(Guid notificationId) => apiClient.PostAsync($"api/notifications/failed/{notificationId}/retry");

    public Task<ApiResult> DismissAsync(Guid notificationId) => apiClient.PostAsync($"api/notifications/failed/{notificationId}/dismiss");
}