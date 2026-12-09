using ECommerceOrderManagement.Application.Common.Abstractions.Messaging;
using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Common.Abstractions.Persistence;
using ECommerceOrderManagement.Application.Common.Messaging;
using ECommerceOrderManagement.Application.Common.Results;

namespace ECommerceOrderManagement.Application.Features.Notifications.RetryFailedNotification;

internal sealed class RetryFailedNotificationCommandHandler(
    IFailedNotificationQueries failedNotificationQueries,
    IFailedNotificationRepository failedNotificationRepository,
    IMessagePublisher messagePublisher,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : ICommandHandler<RetryFailedNotificationCommand>
{
    public async Task<Result> Handle(RetryFailedNotificationCommand command, CancellationToken cancellationToken)
    {
        var notification = await failedNotificationQueries.GetByIdAsync(command.NotificationId, cancellationToken);

        if (notification is null)
        {
            return Result.Failure(NotificationErrors.NotFound(command.NotificationId));
        }

        if (notification.Status != FailedNotificationStatus.Failed)
        {
            return Result.Failure(NotificationErrors.CannotRetry(notification.Id, notification.Status));
        }

        await failedNotificationRepository.MarkAsRetryingAsync(notification.Id, timeProvider.GetUtcNow().UtcDateTime, cancellationToken);

        var saveResult = await unitOfWork.SaveNotificationChangesAsync(notification.Id, cancellationToken);

        if (saveResult.IsFailure)
        {
            return saveResult;
        }

        // Durum önce Retrying olarak kaydedilir; böylece RowVersion aynı anda yapılan ikinci denemeyi engeller.
        // Kuyruğa gönderilemezse kayıt Failed durumuna geri döner ve admin tekrar deneyebilir.

        try
        {
            await messagePublisher.PublishAsync(notification.Payload, cancellationToken);
        }
        catch (Exception exception)
        {
            await failedNotificationRepository.RegisterRetryFailureAsync(notification.Id, $"Message could not be published: {exception.Message}", timeProvider.GetUtcNow().UtcDateTime, CancellationToken.None);

            await unitOfWork.SaveChangesAsync(CancellationToken.None);

            return Result.Failure(NotificationErrors.PublishFailed(notification.Id));
        }

        return Result.Success();
    }
}