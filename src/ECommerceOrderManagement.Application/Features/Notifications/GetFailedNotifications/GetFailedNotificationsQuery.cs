using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Common.Messaging;
using ECommerceOrderManagement.Application.Common.Pagination;

namespace ECommerceOrderManagement.Application.Features.Notifications.GetFailedNotifications;

public sealed record GetFailedNotificationsQuery(FailedNotificationStatus? Status, int PageNumber, int PageSize) : IQuery<PagedResult<GetFailedNotificationsItemResponse>>;