using ECommerceOrderManagement.Application.Common.Abstractions.Persistence;
using ECommerceOrderManagement.Application.Common.Exceptions;
using ECommerceOrderManagement.Application.Common.Results;

namespace ECommerceOrderManagement.Application.Features.Notifications;

internal static class NotificationUnitOfWorkExtensions
{
    public static async Task<Result> SaveNotificationChangesAsync(this IUnitOfWork unitOfWork, Guid notificationId, CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Failure(NotificationErrors.ConcurrencyConflict(notificationId));
        }
    }
}