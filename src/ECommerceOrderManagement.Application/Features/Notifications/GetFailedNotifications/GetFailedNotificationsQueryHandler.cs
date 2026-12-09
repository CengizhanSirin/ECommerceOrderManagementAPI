using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Common.Messaging;
using ECommerceOrderManagement.Application.Common.Pagination;
using ECommerceOrderManagement.Application.Common.Results;

namespace ECommerceOrderManagement.Application.Features.Notifications.GetFailedNotifications;

internal sealed class GetFailedNotificationsQueryHandler(IFailedNotificationQueries failedNotificationQueries)
    : IQueryHandler<GetFailedNotificationsQuery, PagedResult<GetFailedNotificationsItemResponse>>
{
    public async Task<Result<PagedResult<GetFailedNotificationsItemResponse>>> Handle(GetFailedNotificationsQuery query, CancellationToken cancellationToken)
    {
        var notifications = await failedNotificationQueries.GetPagedAsync(query.Status ?? FailedNotificationStatus.Failed, query.PageNumber, query.PageSize, cancellationToken);

        return Result<PagedResult<GetFailedNotificationsItemResponse>>.Success(notifications);
    }
}