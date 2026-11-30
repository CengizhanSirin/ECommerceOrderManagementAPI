using ECommerceOrderManagement.Application.Common.Abstractions.Authentication;
using ECommerceOrderManagement.Application.Common.Authorization;
using ECommerceOrderManagement.Application.Features.Orders;
using ECommerceOrderManagement.Application.Features.Orders.GetOrderById;
using ECommerceOrderManagement.Domain.Orders;
using Moq;

namespace ECommerceOrderManagement.UnitTests.Application.Orders;

public sealed class GetOrderByIdQueryHandlerTests
{
    private readonly Mock<IOrderQueries> _orderQueriesMock = new();
    private readonly Mock<ICurrentUser> _currentUserMock = new();

    [Fact]
    public async Task Handle_ShouldReturnOrder_WhenCustomerOwnsTheOrder()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        _currentUserMock.Setup(user => user.UserId).Returns(customerId);
        _currentUserMock.Setup(user => user.Roles).Returns([ApplicationRoles.Customer]);

        _orderQueriesMock
            .Setup(queries => queries.GetByIdAsync(orderId, CancellationToken.None))
            .ReturnsAsync(CreateOrderResponse(orderId, customerId));

        var handler = new GetOrderByIdQueryHandler(_orderQueriesMock.Object, _currentUserMock.Object);

        // Act
        var result = await handler.Handle(new GetOrderByIdQuery(orderId), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(orderId, result.Value.Id);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFound_WhenCustomerRequestsAnotherCustomersOrder()
    {
        // Arrange

        var otherCustomerId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        _currentUserMock.Setup(user => user.UserId).Returns(customerId);
        _currentUserMock.Setup(user => user.Roles).Returns([ApplicationRoles.Customer]);

        _orderQueriesMock
            .Setup(queries => queries.GetByIdAsync(orderId, CancellationToken.None))
            .ReturnsAsync(CreateOrderResponse(orderId, otherCustomerId));

        var handler = new GetOrderByIdQueryHandler(_orderQueriesMock.Object, _currentUserMock.Object);

        // Act
        var result = await handler.Handle(new GetOrderByIdQuery(orderId), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Orders.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_ShouldReturnOrder_WhenAdminRequestsAnyCustomersOrder()
    {
        // Arrange

        var otherCustomerId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        _currentUserMock.Setup(user => user.UserId).Returns(adminId);
        _currentUserMock.Setup(user => user.Roles).Returns([ApplicationRoles.Admin]);

        _orderQueriesMock
            .Setup(queries => queries.GetByIdAsync(orderId, CancellationToken.None))
            .ReturnsAsync(CreateOrderResponse(orderId, otherCustomerId));

        var handler = new GetOrderByIdQueryHandler(_orderQueriesMock.Object, _currentUserMock.Object);

        // Act
        var result = await handler.Handle(new GetOrderByIdQuery(orderId), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(orderId, result.Value.Id);
    }


    private static GetOrderByIdResponse CreateOrderResponse(Guid orderId, Guid customerId)
    {
        var address = new GetOrderByIdAddressResponse(
         FullName: "Test Customer",
         PhoneNumber: "05555555555",
         Country: "Türkiye",
         City: "İstanbul",
         District: "Kadıköy",
         PostalCode: "34710",
         AddressLine: "Test Sokak No:1");

        return new GetOrderByIdResponse(
            Id: orderId,
            CustomerId: customerId,
            OrderNumber: "ORD-001",
            Status: OrderStatus.Pending,
            Subtotal: 200m,
            DiscountAmount: 0m,
            TotalAmount: 200m,
            CouponCode: null,
            DiscountType: null,
            DiscountValue: null,
            CancellationReason: null,
            ShippingAddress: address,
            BillingAddress: address,
            Items: [],
            CreatedAtUtc: DateTime.UtcNow,
            UpdatedAtUtc: null);
    }

}