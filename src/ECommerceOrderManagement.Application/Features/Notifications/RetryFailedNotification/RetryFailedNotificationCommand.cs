using ECommerceOrderManagement.Application.Common.Messaging;

namespace ECommerceOrderManagement.Application.Features.Notifications.RetryFailedNotification;

public sealed record RetryFailedNotificationCommand(Guid NotificationId) : ICommand;