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
}