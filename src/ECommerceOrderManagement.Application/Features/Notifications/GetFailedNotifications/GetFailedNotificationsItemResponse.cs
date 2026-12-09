using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;

namespace ECommerceOrderManagement.Application.Features.Notifications.GetFailedNotifications;

public sealed record GetFailedNotificationsItemResponse(
    Guid Id,
    string Type,
    Guid OrderId,
    string? OrderNumber,
    string? RecipientEmail,
    FailedNotificationStatus Status,
    int FailureCount,
    string LastError,
    DateTime FirstFailedAtUtc,
    DateTime LastFailedAtUtc,
    DateTime? LastRetriedAtUtc,
    DateTime? ResolvedAtUtc,
    DateTime? DismissedAtUtc);