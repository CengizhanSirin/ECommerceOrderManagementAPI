using ECommerceOrderManagement.AdminPanel.Models;

namespace ECommerceOrderManagement.AdminPanel.Services;

public sealed class DashboardService(ApiClient apiClient)
{
    public Task<ApiResult<DashboardSummary>> GetSummaryAsync()
    {
        return apiClient.GetAsync<DashboardSummary>("api/dashboard/summary");
    }
}