using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Common.Abstractions.Persistence;
using ECommerceOrderManagement.Application.Common.Messaging;
using ECommerceOrderManagement.Application.Common.Results;

namespace ECommerceOrderManagement.Application.Features.Notifications.DismissFailedNotification;

internal sealed class DismissFailedNotificationCommandHandler(
    IFailedNotificationQueries failedNotificationQueries,
    IFailedNotificationRepository failedNotificationRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : ICommandHandler<DismissFailedNotificationCommand>
{
    public async Task<Result> Handle(DismissFailedNotificationCommand command, CancellationToken cancellationToken)
    {
        var notification = await failedNotificationQueries.GetByIdAsync(command.NotificationId, cancellationToken);

        if (notification is null)
        {
            return Result.Failure(NotificationErrors.NotFound(command.NotificationId));
        }

        if (notification.Status != FailedNotificationStatus.Failed)
        {
            return Result.Failure(NotificationErrors.CannotDismiss(notification.Id, notification.Status));
        }

        await failedNotificationRepository.DismissAsync(notification.Id, timeProvider.GetUtcNow().UtcDateTime, cancellationToken);

        return await unitOfWork.SaveNotificationChangesAsync(notification.Id, cancellationToken);
    }
}