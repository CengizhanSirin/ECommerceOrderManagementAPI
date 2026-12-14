namespace ECommerceOrderManagement.AdminPanel.Models;

public enum FailedNotificationStatus
{
    Failed = 1,
    Retrying = 2,
    Resolved = 3,
    Dismissed = 4
}

public sealed record FailedNotificationItem(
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

public static class NotificationDisplay
{
    public static string ToDisplayName(this FailedNotificationStatus status) => status switch
    {
        FailedNotificationStatus.Failed => "Bekliyor",
        FailedNotificationStatus.Retrying => "Tekrar Gönderiliyor",
        FailedNotificationStatus.Resolved => "Gönderildi",
        FailedNotificationStatus.Dismissed => "Yok Sayıldı",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this FailedNotificationStatus status) => status switch
    {
        FailedNotificationStatus.Failed => "text-bg-danger",
        FailedNotificationStatus.Retrying => "text-bg-info",
        FailedNotificationStatus.Resolved => "text-bg-success",
        FailedNotificationStatus.Dismissed => "text-bg-secondary",
        _ => "text-bg-light"
    };

    public static string ToNotificationDisplayName(string type) => type switch
    {
        "PaymentSucceededDomainEvent" => "Sipariş onay e-postası",
        _ => type
    };
}