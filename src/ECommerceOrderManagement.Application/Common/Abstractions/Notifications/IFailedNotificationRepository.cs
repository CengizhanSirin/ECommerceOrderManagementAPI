namespace ECommerceOrderManagement.Application.Common.Abstractions.Notifications;

public interface IFailedNotificationRepository
{
    Task RegisterFailureAsync(FailedNotificationFailure failure, CancellationToken cancellationToken = default);

    Task<bool> MarkAsResolvedAsync(string type, Guid referenceId, DateTime resolvedAtUtc, CancellationToken cancellationToken = default);

    Task<bool> MarkAsRetryingAsync(Guid id, DateTime retriedAtUtc, CancellationToken cancellationToken = default);

    Task<bool> DismissAsync(Guid id, DateTime dismissedAtUtc, CancellationToken cancellationToken = default);

    Task<bool> RegisterRetryFailureAsync(Guid id, string error, DateTime failedAtUtc, CancellationToken cancellationToken = default);
}