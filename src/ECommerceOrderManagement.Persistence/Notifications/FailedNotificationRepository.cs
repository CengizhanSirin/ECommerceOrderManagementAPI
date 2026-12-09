using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerceOrderManagement.Persistence.Notifications;

internal sealed class FailedNotificationRepository(ApplicationDbContext dbContext) : IFailedNotificationRepository
{
    public async Task<bool> MarkAsResolvedAsync(string type, Guid referenceId, DateTime resolvedAtUtc, CancellationToken cancellationToken = default)
    {
        var notification = await dbContext.FailedNotifications
            .SingleOrDefaultAsync(item => item.Type == type && item.ReferenceId == referenceId, cancellationToken);

        if (notification is null || notification.Status is not (FailedNotificationStatus.Failed or FailedNotificationStatus.Retrying))
        {
            return false;
        }

        notification.MarkAsResolved(resolvedAtUtc);

        return true;
    }

    public async Task RegisterFailureAsync(FailedNotificationFailure failure, CancellationToken cancellationToken = default)
    {
        var notification = await dbContext.FailedNotifications
            .SingleOrDefaultAsync(item => item.Type == failure.Type && item.ReferenceId == failure.ReferenceId, cancellationToken);

        if (notification is null)
        {
            dbContext.FailedNotifications.Add(new FailedNotification(
                failure.Type,
                failure.ReferenceId,
                failure.OrderId,
                failure.OrderNumber,
                failure.RecipientEmail,
                failure.Payload,
                failure.Error,
                failure.FailedAtUtc));

            return;
        }

        notification.RegisterFailure(failure.Error, failure.FailedAtUtc);
    }

    public async Task<bool> MarkAsRetryingAsync(Guid id, DateTime retriedAtUtc, CancellationToken cancellationToken = default)
    {
        var notification = await dbContext.FailedNotifications.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (notification is null)
        {
            return false;
        }

        notification.MarkAsRetrying(retriedAtUtc);

        return true;
    }

    public async Task<bool> DismissAsync(Guid id, DateTime dismissedAtUtc, CancellationToken cancellationToken = default)
    {
        var notification = await dbContext.FailedNotifications.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (notification is null)
        {
            return false;
        }

        notification.Dismiss(dismissedAtUtc);

        return true;
    }

    public async Task<bool> RegisterRetryFailureAsync(Guid id, string error, DateTime failedAtUtc, CancellationToken cancellationToken = default)
    {
        var notification = await dbContext.FailedNotifications.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (notification is null)
        {
            return false;
        }

        notification.RegisterFailure(error, failedAtUtc);

        return true;
    }
}