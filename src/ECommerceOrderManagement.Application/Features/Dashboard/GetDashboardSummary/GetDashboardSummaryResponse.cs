namespace ECommerceOrderManagement.Application.Features.Dashboard.GetDashboardSummary;

public sealed record GetDashboardSummaryResponse(
    int TotalOrders,
    int PendingOrders,
    int PaidOrders,
    int ProcessingOrders,
    int ShippedOrders,
    int DeliveredOrders,
    int CancelledOrders,
    decimal TotalRevenue,
    int TotalProducts,
    int ActiveProducts,
    int LowStockProducts,
    int OutOfStockProducts,
    int FailedNotifications);