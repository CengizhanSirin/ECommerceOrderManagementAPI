namespace ECommerceOrderManagement.Application.Common.Abstractions.Notifications;

public interface IFailedNotificationRepository
{
    Task RegisterFailureAsync(FailedNotificationFailure failure, CancellationToken cancellationToken = default);

    Task<bool> MarkAsResolvedAsync(string type, Guid referenceId, DateTime resolvedAtUtc, CancellationToken cancellationToken = default);
}