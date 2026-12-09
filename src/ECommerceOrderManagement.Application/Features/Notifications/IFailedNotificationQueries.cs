using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Common.Pagination;
using ECommerceOrderManagement.Application.Features.Notifications.GetFailedNotifications;

namespace ECommerceOrderManagement.Application.Features.Notifications;

public interface IFailedNotificationQueries
{
    Task<PagedResult<GetFailedNotificationsItemResponse>> GetPagedAsync(FailedNotificationStatus status, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<FailedNotificationReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}