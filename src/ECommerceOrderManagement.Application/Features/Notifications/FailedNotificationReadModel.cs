using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;

namespace ECommerceOrderManagement.Application.Features.Notifications;

public sealed record FailedNotificationReadModel(Guid Id, string Payload, FailedNotificationStatus Status);