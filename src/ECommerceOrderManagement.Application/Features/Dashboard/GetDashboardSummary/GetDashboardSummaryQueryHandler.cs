using ECommerceOrderManagement.Application.Common.Messaging;
using ECommerceOrderManagement.Application.Common.Results;

namespace ECommerceOrderManagement.Application.Features.Dashboard.GetDashboardSummary;

internal sealed class GetDashboardSummaryQueryHandler(IDashboardQueries dashboardQueries) : IQueryHandler<GetDashboardSummaryQuery, GetDashboardSummaryResponse>
{
    public async Task<Result<GetDashboardSummaryResponse>> Handle(GetDashboardSummaryQuery query, CancellationToken cancellationToken)
    {
        var summary = await dashboardQueries.GetSummaryAsync(cancellationToken);

        return Result<GetDashboardSummaryResponse>.Success(summary);
    }
}