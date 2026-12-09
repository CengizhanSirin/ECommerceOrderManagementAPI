using ECommerceOrderManagement.Application.Common.Messaging;

namespace ECommerceOrderManagement.Application.Features.Notifications.DismissFailedNotification;

public sealed record DismissFailedNotificationCommand(Guid NotificationId) : ICommand;