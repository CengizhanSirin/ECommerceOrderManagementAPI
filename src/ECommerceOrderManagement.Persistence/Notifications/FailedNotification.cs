using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;

namespace ECommerceOrderManagement.Persistence.Notifications;

public sealed class FailedNotification
{
    private const int MaxErrorLength = 2000;

    public Guid Id { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public Guid OrderId { get; private set; }

    public string? OrderNumber { get; private set; }

    public string? RecipientEmail { get; private set; }

    public Guid ReferenceId { get; private set; }

    public string Payload { get; private set; } = string.Empty;

    public FailedNotificationStatus Status { get; private set; }

    public string LastError { get; private set; } = string.Empty;

    public int FailureCount { get; private set; }

    public DateTime FirstFailedAtUtc { get; private set; }

    public DateTime LastFailedAtUtc { get; private set; }

    public DateTime? LastRetriedAtUtc { get; private set; }

    public DateTime? ResolvedAtUtc { get; private set; }

    public DateTime? DismissedAtUtc { get; private set; }

    private FailedNotification()
    {

    }

    public FailedNotification(string type, Guid referenceId, Guid orderId, string? orderNumber, string? recipientEmail, string payload, string error, DateTime failedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Notification type is required.", nameof(type));

        if (referenceId == Guid.Empty)
            throw new ArgumentException("Reference ID cannot be empty.", nameof(referenceId));

        if (string.IsNullOrWhiteSpace(payload))
            throw new ArgumentException("Notification payload is required.", nameof(payload));

        Id = Guid.NewGuid();
        Type = type;
        ReferenceId = referenceId;
        OrderId = orderId;
        OrderNumber = orderNumber;
        RecipientEmail = recipientEmail;
        Payload = payload;
        Status = FailedNotificationStatus.Failed;
        FailureCount = 1;
        LastError = NormalizeError(error);
        FirstFailedAtUtc = failedAtUtc;
        LastFailedAtUtc = failedAtUtc;
    }

    public void RegisterFailure(string error, DateTime failedAtUtc)
    {
        if (Status is not (FailedNotificationStatus.Failed or FailedNotificationStatus.Retrying))
        {
            throw new InvalidOperationException($"A notification in '{Status}' status cannot register a new failure.");
        }

        Status = FailedNotificationStatus.Failed;
        FailureCount++;
        LastError = NormalizeError(error);
        LastFailedAtUtc = failedAtUtc;
    }

    public void MarkAsRetrying(DateTime retriedAtUtc)
    {
        EnsureStatus(FailedNotificationStatus.Failed, "Only failed notifications can be retried.");

        Status = FailedNotificationStatus.Retrying;
        LastRetriedAtUtc = retriedAtUtc;
    }

    public void MarkAsResolved(DateTime resolvedAtUtc)
    {
        if (Status is not (FailedNotificationStatus.Failed or FailedNotificationStatus.Retrying))
        {
            throw new InvalidOperationException($"A notification in '{Status}' status cannot be resolved.");
        }

        Status = FailedNotificationStatus.Resolved;
        ResolvedAtUtc = resolvedAtUtc;
    }

    public void Dismiss(DateTime dismissedAtUtc)
    {
        EnsureStatus(FailedNotificationStatus.Failed, "Only failed notifications can be dismissed.");

        Status = FailedNotificationStatus.Dismissed;
        DismissedAtUtc = dismissedAtUtc;
    }

    private void EnsureStatus(FailedNotificationStatus expectedStatus, string errorMessage)
    {
        if (Status != expectedStatus)
        {
            throw new InvalidOperationException(errorMessage);
        }
    }

    private static string NormalizeError(string error)
    {
        var trimmed = string.IsNullOrWhiteSpace(error) ? "Unknown error." : error.Trim();

        return trimmed.Length > MaxErrorLength ? trimmed[..MaxErrorLength] : trimmed;
    }
}