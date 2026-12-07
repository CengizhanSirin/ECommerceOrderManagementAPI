using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Persistence.Notifications;

namespace ECommerceOrderManagement.UnitTests.Persistence.Notifications;

public sealed class FailedNotificationTests
{
    private static readonly DateTime Now = new(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc);

    private static FailedNotification CreateNotification(string error = "SMTP authentication failed.")
    {
        return new FailedNotification(
            type: "PaymentSucceededDomainEvent",
            referenceId: Guid.NewGuid(),
            orderId: Guid.NewGuid(),
            orderNumber: "ORD-001",
            recipientEmail: "customer@test.local",
            payload: "{\"paymentId\":\"p-1\"}",
            error: error,
            failedAtUtc: Now);
    }

    [Fact]
    public void Constructor_ShouldStartAsFailedWithFailureCountOne()
    {
        // Act
        var notification = CreateNotification();

        // Assert
        Assert.Equal(FailedNotificationStatus.Failed, notification.Status);
        Assert.Equal(1, notification.FailureCount);
        Assert.Equal(Now, notification.FirstFailedAtUtc);
        Assert.Equal(Now, notification.LastFailedAtUtc);
        Assert.Null(notification.ResolvedAtUtc);
        Assert.Null(notification.DismissedAtUtc);
    }

    [Fact]
    public void RegisterFailure_ShouldReturnToFailedAndIncreaseCount_WhenRetryAlsoFails()
    {
        // Arrange
        var notification = CreateNotification();
        notification.MarkAsRetrying(Now.AddMinutes(5));

        // Act
        notification.RegisterFailure("SMTP server is unreachable.", Now.AddMinutes(6));

        // Assert
        Assert.Equal(FailedNotificationStatus.Failed, notification.Status);
        Assert.Equal(2, notification.FailureCount);
        Assert.Equal("SMTP server is unreachable.", notification.LastError);
        Assert.Equal(Now.AddMinutes(6), notification.LastFailedAtUtc);
        Assert.Equal(Now, notification.FirstFailedAtUtc);
    }

    [Fact]
    public void Dismiss_ShouldThrow_WhenNotificationIsRetrying()
    {
        // Arrange
        var notification = CreateNotification();
        notification.MarkAsRetrying(Now.AddMinutes(1));

        // Act & Assert
        // Kuyrukta bekleyen bir bildirim yok sayılamaz; sonucu (gönderildi/başarısız) beklenmeli.
        Assert.Throws<InvalidOperationException>(() => notification.Dismiss(Now.AddMinutes(2)));
    }

    [Fact]
    public void MarkAsRetrying_ShouldThrow_WhenNotificationIsAlreadyResolved()
    {
        // Arrange
        var notification = CreateNotification();
        notification.MarkAsResolved(Now.AddMinutes(1));

        // Act & Assert
        // Müşteriye aynı e-postanın ikinci kez gitmemesi için gönderilmiş bildirim tekrar kuyruğa alınamaz.
        Assert.Throws<InvalidOperationException>(() => notification.MarkAsRetrying(Now.AddMinutes(2)));

        Assert.Equal(FailedNotificationStatus.Resolved, notification.Status);
    }

    [Fact]
    public void Constructor_ShouldTruncateErrorTo2000Characters_WhenErrorIsTooLong()
    {
        // Act
        var notification = CreateNotification(error: new string('x', 2500));

        // Assert
        Assert.Equal(2000, notification.LastError.Length);
    }
}