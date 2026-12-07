namespace ECommerceOrderManagement.Application.Common.Abstractions.Notifications;

public enum FailedNotificationStatus
{
    Failed = 1,
    Retrying = 2,
    Resolved = 3,
    Dismissed = 4
}