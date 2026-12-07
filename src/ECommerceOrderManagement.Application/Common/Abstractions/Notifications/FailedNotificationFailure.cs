namespace ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
public sealed record FailedNotificationFailure(
    string Type,
    Guid ReferenceId,
    Guid OrderId,
    string? OrderNumber,
    string? RecipientEmail,
    string Payload,
    string Error,
    DateTime FailedAtUtc);