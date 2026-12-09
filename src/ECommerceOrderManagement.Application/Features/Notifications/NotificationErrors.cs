using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Common.Results;

namespace ECommerceOrderManagement.Application.Features.Notifications;

public static class NotificationErrors
{
    public static Error NotFound(Guid id)
    {
        return Error.NotFound("Notifications.NotFound", $"A notification for ID '{id}' was not found.");
    }

    public static Error CannotRetry(Guid id, FailedNotificationStatus status)
    {
        return Error.Conflict("Notifications.CannotRetry", $"The notification for ID '{id}' cannot be retried in its current state ({status}).");
    }

    public static Error CannotDismiss(Guid id, FailedNotificationStatus status)
    {
        return Error.Conflict("Notifications.CannotDismiss", $"The notification for ID '{id}' cannot be dismissed in its current state ({status}).");
    }

    public static Error ConcurrencyConflict(Guid id)
    {
        return Error.Conflict("Notifications.ConcurrencyConflict", $"The notification for ID '{id}' was modified by another operation. Please retry.");
    }

    public static Error PublishFailed(Guid id)
    {
        return Error.ServiceUnavailable("Notifications.PublishFailed", $"The notification for ID '{id}' failed to publish. Please try again later.");
    }
}