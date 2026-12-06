using ECommerceOrderManagement.Application.Features.Dashboard.GetDashboardSummary;

namespace ECommerceOrderManagement.Application.Features.Dashboard;

public interface IDashboardQueries
{
    Task<GetDashboardSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default);
}
