namespace ECommerceOrderManagement.AdminPanel.Models;

public sealed record OrderListItem(
    Guid Id,
    Guid CustomerId,
    string OrderNumber,
    OrderStatus Status,
    int ItemCount,
    decimal TotalAmount,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record OrderAddress(string FullName, string PhoneNumber, string Country, string City, string District, string? PostalCode, string AddressLine);

public sealed record OrderLine(Guid Id, Guid ProductId, string ProductName, string Sku, decimal UnitPrice, int Quantity, decimal LineTotal);

public sealed record OrderDetail(
    Guid Id,
    Guid CustomerId,
    string OrderNumber,
    OrderStatus Status,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal TotalAmount,
    string? CouponCode,
    DiscountType? DiscountType,
    decimal? DiscountValue,
    string? CancellationReason,
    OrderAddress ShippingAddress,
    OrderAddress BillingAddress,
    List<OrderLine> Items,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record CancelOrderRequest(string Reason);