using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;

namespace ECommerceOrderManagement.API.Features.Notifications.GetFailedNotifications;

public sealed class GetFailedNotificationsRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;

    public FailedNotificationStatus? Status { get; init; }
}