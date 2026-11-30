using ECommerceOrderManagement.Application.Common.Abstractions.Authentication;
using ECommerceOrderManagement.Application.Common.Abstractions.Persistence;
using ECommerceOrderManagement.Application.Common.Authorization;
using ECommerceOrderManagement.Application.Features.Inventory;
using ECommerceOrderManagement.Application.Features.Orders;
using ECommerceOrderManagement.Application.Features.Orders.CancelOrder;
using ECommerceOrderManagement.Domain.Inventory;
using ECommerceOrderManagement.Domain.Orders;
using Moq;

namespace ECommerceOrderManagement.UnitTests.Application.Orders;

public sealed class CancelOrderCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
    private readonly Mock<IInventoryRepository> _inventoryRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ICurrentUser> _currentUserMock = new();

    [Fact]
    public async Task Handle_ShouldReturnNotFoundWithoutCancelling_WhenCustomerCancelsAnotherCustomersOrder()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var otherCustomerId = Guid.NewGuid();

        var order = CreateOrder(ownerId, productId: Guid.NewGuid(), quantity: 2);

        SetupCurrentUser(otherCustomerId, ApplicationRoles.Customer);

        _orderRepositoryMock
            .Setup(repository => repository.GetByIdWithItemsAsync(order.Id, CancellationToken.None))
            .ReturnsAsync(order);

        // Act
        var result = await CreateHandler().Handle(new CancelOrderCommand(order.Id, "Not my order"), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Orders.NotFound", result.Error.Code);
        Assert.Equal(OrderStatus.Pending, order.Status);

        _inventoryRepositoryMock.Verify(
            repository => repository.GetByProductIdsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()),
            Times.Never());

        _unitOfWorkMock.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFound_WhenCustomerCancelsAnotherCustomersShippedOrder()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var otherCustomerId = Guid.NewGuid();

        var order = CreateOrder(ownerId, productId: Guid.NewGuid(), quantity: 1);
        order.MarkAsPaid();
        order.StartProcessing();
        order.Ship();

        SetupCurrentUser(otherCustomerId, ApplicationRoles.Customer);

        _orderRepositoryMock
            .Setup(repository => repository.GetByIdWithItemsAsync(order.Id, CancellationToken.None))
            .ReturnsAsync(order);

        // Act
        var result = await CreateHandler().Handle(new CancelOrderCommand(order.Id, "Not my order"), CancellationToken.None);

        // Assert

        Assert.True(result.IsFailure);
        Assert.Equal("Orders.NotFound", result.Error.Code);
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public async Task Handle_ShouldCancelAndReleaseStock_WhenAdminCancelsAnyCustomersOrder()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var order = CreateOrder(ownerId, productId, quantity: 3);

        var inventoryItem = InventoryItem.Create(productId, initialQuantity: 10, reorderLevel: 1);

        inventoryItem.ReserveStock(3, "Order reserved stock");

        SetupCurrentUser(adminId, ApplicationRoles.Admin);

        _orderRepositoryMock
            .Setup(repository => repository.GetByIdWithItemsAsync(order.Id, CancellationToken.None)).ReturnsAsync(order);

        _inventoryRepositoryMock
            .Setup(repository => repository.GetByProductIdsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), CancellationToken.None))
            .ReturnsAsync([inventoryItem]);

        _unitOfWorkMock
         .Setup(unitOfWork => unitOfWork.SaveChangesAsync(CancellationToken.None))
         .ReturnsAsync(1);

        // Act
        var result = await CreateHandler().Handle(new CancelOrderCommand(order.Id, "Customer called"), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(0, inventoryItem.ReservedQuantity);

        _unitOfWorkMock.Verify(unitOfWork => unitOfWork.SaveChangesAsync(CancellationToken.None), Times.Once());
    }

    [Fact]
    public async Task Handle_ShouldCancel_WhenCustomerCancelsOwnOrder()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var order = CreateOrder(ownerId, productId, quantity: 3);

        var inventoryItem = InventoryItem.Create(productId, initialQuantity: 10, reorderLevel: 1);

        inventoryItem.ReserveStock(3, "Order reserved stock");

        SetupCurrentUser(ownerId, ApplicationRoles.Customer);

        _orderRepositoryMock
            .Setup(repository => repository.GetByIdWithItemsAsync(order.Id, CancellationToken.None)).ReturnsAsync(order);

        _inventoryRepositoryMock
            .Setup(repository => repository.GetByProductIdsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), CancellationToken.None))
            .ReturnsAsync([inventoryItem]);

        _unitOfWorkMock
         .Setup(unitOfWork => unitOfWork.SaveChangesAsync(CancellationToken.None))
         .ReturnsAsync(1);

        // Act
        var result = await CreateHandler().Handle(new CancelOrderCommand(order.Id, "Changed my mind"), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(0, inventoryItem.ReservedQuantity);

        _unitOfWorkMock.Verify(unitOfWork => unitOfWork.SaveChangesAsync(CancellationToken.None), Times.Once());
    }

    private CancelOrderCommandHandler CreateHandler() => new(
        _orderRepositoryMock.Object,
        _inventoryRepositoryMock.Object,
        _unitOfWorkMock.Object,
        _currentUserMock.Object);

    private void SetupCurrentUser(Guid userId, string role)
    {
        _currentUserMock.Setup(user => user.UserId).Returns(userId);
        _currentUserMock.Setup(user => user.Roles).Returns([role]);
    }

    private static Order CreateOrder(Guid customerId, Guid productId, int quantity)
    {
        var address = OrderAddress.Create(
            fullName: "Test Customer",
            phoneNumber: "05555555555",
            country: "Türkiye",
            city: "İstanbul",
            district: "Kadıköy",
            postalCode: "34710",
            addressLine: "Test Sokak No:1");

        return Order.Create(customerId, "ORD-001", address, address, [new OrderItemSnapshot(productId, "Product A", "SKU-001", 100m, quantity)]);
    }
}