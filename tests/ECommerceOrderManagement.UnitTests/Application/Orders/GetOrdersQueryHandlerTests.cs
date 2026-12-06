using ECommerceOrderManagement.Application.Common.Abstractions.Authentication;
using ECommerceOrderManagement.Application.Common.Authorization;
using ECommerceOrderManagement.Application.Common.Pagination;
using ECommerceOrderManagement.Application.Features.Orders;
using ECommerceOrderManagement.Application.Features.Orders.GetOrders;
using Moq;

namespace ECommerceOrderManagement.UnitTests.Application.Orders;

public sealed class GetOrdersQueryHandlerTests
{
    private readonly Mock<IOrderQueries> _orderQueriesMock = new();
    private readonly Mock<ICurrentUser> _currentUserMock = new();

    private static readonly GetOrdersQuery Query = new(PageNumber: 1, PageSize: 10, SearchTerm: null, Status: null, SortBy: null, SortDirection: null);

    public GetOrdersQueryHandlerTests()
    {
        _orderQueriesMock
        .Setup(queries => queries.GetPagedAsync(It.IsAny<GetOrdersQuery>(), It.IsAny<Guid?>(), CancellationToken.None))
        .ReturnsAsync(new PagedResult<GetOrdersItemResponse>([], 1, 10, 0));
    }

    private GetOrdersQueryHandler CreateHandler() => new(_orderQueriesMock.Object, _currentUserMock.Object);

    [Fact]
    public async Task Handle_ShouldFilterByCurrentCustomer_WhenUserIsCustomer()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _currentUserMock.Setup(user => user.UserId).Returns(customerId);
        _currentUserMock.Setup(user => user.Roles).Returns([ApplicationRoles.Customer]);

        // Act
        var result = await CreateHandler().Handle(Query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);

        _orderQueriesMock.Verify(queries => queries.GetPagedAsync(Query, customerId, CancellationToken.None), Times.Once());
    }

    [Fact]
    public async Task Handle_ShouldNotFilterByCustomer_WhenUserIsAdmin()
    {
        // Arrange
        _currentUserMock.Setup(user => user.UserId).Returns(Guid.NewGuid());
        _currentUserMock.Setup(user => user.Roles).Returns([ApplicationRoles.Admin]);

        // Act
        var result = await CreateHandler().Handle(Query, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);

        _orderQueriesMock.Verify(queries => queries.GetPagedAsync(Query, null, CancellationToken.None), Times.Once());
    }
}