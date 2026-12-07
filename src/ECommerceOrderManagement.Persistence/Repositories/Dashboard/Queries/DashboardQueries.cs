using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Features.Dashboard;
using ECommerceOrderManagement.Application.Features.Dashboard.GetDashboardSummary;
using ECommerceOrderManagement.Domain.Orders;
using ECommerceOrderManagement.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerceOrderManagement.Persistence.Repositories.Dashboard.Queries;

internal sealed class DashboardQueries(ApplicationDbContext dbContext) : IDashboardQueries
{
    private static readonly OrderStatus[] RevenueStatuses =
    [
        OrderStatus.Paid,
        OrderStatus.Processing,
        OrderStatus.Shipped,
        OrderStatus.Delivered
    ];

    public async Task<GetDashboardSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var orderStats = await dbContext.Orders
            .AsNoTracking()
           .GroupBy(order => order.Status)
           .Select(group => new
           {
               Status = group.Key,
               Count = group.Count(),
               TotalAmount = group.Sum(order => order.TotalAmount)
           })
           .ToListAsync(cancellationToken);

        int CountOf(OrderStatus status) => orderStats.FirstOrDefault(stat => stat.Status == status)?.Count ?? 0;

        var totalRevenue = orderStats
            .Where(stat => RevenueStatuses.Contains(stat.Status))
            .Sum(stat => stat.TotalAmount);

        var totalProducts = await dbContext.Products.AsNoTracking().CountAsync(cancellationToken);

        var activeProducts = await dbContext.Products.AsNoTracking().CountAsync(product => product.IsActive, cancellationToken);

        var lowStockProducts = await dbContext.InventoryItems
            .AsNoTracking()
            .CountAsync(item => item.QuantityOnHand - item.ReservedQuantity <= item.ReorderLevel, cancellationToken);

        var outOfStockProducts = await dbContext.InventoryItems
            .AsNoTracking()
            .CountAsync(item => item.QuantityOnHand - item.ReservedQuantity == 0, cancellationToken);

        var failedNotifications = await dbContext.FailedNotifications
            .AsNoTracking()
            .CountAsync(item => item.Status == FailedNotificationStatus.Failed, cancellationToken);

        return new GetDashboardSummaryResponse(
            TotalOrders: orderStats.Sum(stat => stat.Count),
            PendingOrders: CountOf(OrderStatus.Pending),
            PaidOrders: CountOf(OrderStatus.Paid),
            ProcessingOrders: CountOf(OrderStatus.Processing),
            ShippedOrders: CountOf(OrderStatus.Shipped),
            DeliveredOrders: CountOf(OrderStatus.Delivered),
            CancelledOrders: CountOf(OrderStatus.Cancelled),
            TotalRevenue: totalRevenue,
            TotalProducts: totalProducts,
            ActiveProducts: activeProducts,
            LowStockProducts: lowStockProducts,
            OutOfStockProducts: outOfStockProducts,
            FailedNotifications: failedNotifications
        );
    }
}