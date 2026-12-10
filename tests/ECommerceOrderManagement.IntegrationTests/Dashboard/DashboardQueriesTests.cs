using ECommerceOrderManagement.Domain.Orders;
using ECommerceOrderManagement.Persistence.Contexts;
using ECommerceOrderManagement.Persistence.Notifications;
using ECommerceOrderManagement.Persistence.Repositories.Dashboard.Queries;
using Microsoft.EntityFrameworkCore;

namespace ECommerceOrderManagement.IntegrationTests.Dashboard;

[Collection(DatabaseCollection.Name)]
public sealed class DashboardQueriesTests
{
    private static OrderAddress CreateAddress()
    {
        return OrderAddress.Create(
            fullName: "Dashboard Test",
            phoneNumber: "05555555555",
            country: "Türkiye",
            city: "İstanbul",
            district: "Kadıköy",
            postalCode: "34710",
            addressLine: "Test Sokak No:1");
    }

    private static Order CreateOrder(decimal unitPrice)
    {
        // Sipariş numarası tekil olmalı.
        var orderNumber = "DASH-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

        return Order.Create(Guid.NewGuid(), orderNumber, CreateAddress(), CreateAddress(),
            [new OrderItemSnapshot(Guid.NewGuid(), "Dashboard Product", "DASH-SKU", unitPrice, 1)]);
    }

    private static FailedNotification CreateFailedNotification()
    {
        return new FailedNotification(
            type: "DashboardTestNotification",
            referenceId: Guid.NewGuid(),
            orderId: Guid.NewGuid(),
            orderNumber: "DASH-FAILED",
            recipientEmail: "dashboard@test.local",
            payload: "{\"test\":true}",
            error: "SMTP failed.",
            failedAtUtc: DateTime.UtcNow);
    }

    [Fact]
    public async Task GetSummaryAsync_ShouldCalculateSummaryFromOrderAndNotificationStatuses()
    {
        var connectionString = Environment.GetEnvironmentVariable("ECOMMERCE_INTEGRATION_TEST_CONNECTION_STRING");

        Assert.False(string.IsNullOrWhiteSpace(connectionString), "ECOMMERCE_INTEGRATION_TEST_CONNECTION_STRING is not configured.");

        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(connectionString).Options;

        await using var context = new ApplicationDbContext(options);

        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var queries = new DashboardQueries(context);

            // Veritabanında başka veriler de olabileceği için önceki ve sonraki değerlerin FARKINA bakıyoruz.
            var before = await queries.GetSummaryAsync();

            // Arrange: her durumdan bir sipariş.
            var pendingOrder = CreateOrder(100m);

            var paidOrder = CreateOrder(200m);
            paidOrder.MarkAsPaid();

            var deliveredOrder = CreateOrder(300m);
            deliveredOrder.MarkAsPaid();
            deliveredOrder.StartProcessing();
            deliveredOrder.Ship();
            deliveredOrder.Deliver();

            var cancelledOrder = CreateOrder(400m);
            cancelledOrder.Cancel("Dashboard test");

            context.Orders.AddRange(pendingOrder, paidOrder, deliveredOrder, cancelledOrder);

            var failedNotification = CreateFailedNotification();

            var resolvedNotification = CreateFailedNotification();
            resolvedNotification.MarkAsResolved(DateTime.UtcNow);

            context.FailedNotifications.AddRange(failedNotification, resolvedNotification);

            await context.SaveChangesAsync();

            // Act
            var after = await queries.GetSummaryAsync();

            // Assert
            Assert.Equal(4, after.TotalOrders - before.TotalOrders);
            Assert.Equal(1, after.PendingOrders - before.PendingOrders);
            Assert.Equal(1, after.PaidOrders - before.PaidOrders);
            Assert.Equal(1, after.DeliveredOrders - before.DeliveredOrders);
            Assert.Equal(1, after.CancelledOrders - before.CancelledOrders);
            Assert.Equal(1, after.FailedNotifications - before.FailedNotifications);

            // Ciro: sadece ödenmiş (200) ve teslim edilmiş (300) siparişler. Bekleyen (100) ve iptal (400) sayılmaz.
            Assert.Equal(500m, after.TotalRevenue - before.TotalRevenue);
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }
}