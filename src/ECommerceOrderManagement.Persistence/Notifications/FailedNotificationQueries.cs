using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Common.Pagination;
using ECommerceOrderManagement.Application.Features.Notifications;
using ECommerceOrderManagement.Application.Features.Notifications.GetFailedNotifications;
using ECommerceOrderManagement.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerceOrderManagement.Persistence.Notifications;

internal sealed class FailedNotificationQueries(ApplicationDbContext dbContext) : IFailedNotificationQueries
{
    public Task<FailedNotificationReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.FailedNotifications
            .AsNoTracking()
            .Where(notification => notification.Id == id)
            .Select(notification => new FailedNotificationReadModel(notification.Id, notification.Payload, notification.Status))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<GetFailedNotificationsItemResponse>> GetPagedAsync(FailedNotificationStatus status, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        IQueryable<FailedNotification> query = dbContext.FailedNotifications.AsNoTracking().Where(notification => notification.Status == status);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(notification => notification.LastFailedAtUtc)
            .ThenBy(notification => notification.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(notification => new GetFailedNotificationsItemResponse(
                notification.Id,
                notification.Type,
                notification.OrderId,
                notification.OrderNumber,
                notification.RecipientEmail,
                notification.Status,
                notification.FailureCount,
                notification.LastError,
                notification.FirstFailedAtUtc,
                notification.LastFailedAtUtc,
                notification.LastRetriedAtUtc,
                notification.ResolvedAtUtc,
                notification.DismissedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<GetFailedNotificationsItemResponse>(items, pageNumber, pageSize, totalCount);
    }
}