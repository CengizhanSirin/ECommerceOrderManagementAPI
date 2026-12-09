using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Common.Abstractions.Persistence;
using ECommerceOrderManagement.Application.Features.Notifications;
using ECommerceOrderManagement.Application.Features.Notifications.DismissFailedNotification;
using Moq;

namespace ECommerceOrderManagement.UnitTests.Application.Notifications;

public sealed class DismissFailedNotificationCommandHandlerTests
{
    private readonly Mock<IFailedNotificationQueries> _failedNotificationQueriesMock = new();
    private readonly Mock<IFailedNotificationRepository> _failedNotificationRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    [Fact]
    public async Task Handle_ShouldNotDismiss_WhenNotificationIsRetrying()
    {
        // Arrange
        var id = Guid.NewGuid();

        _failedNotificationQueriesMock
            .Setup(queries => queries.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FailedNotificationReadModel(id, "{}", FailedNotificationStatus.Retrying));

        var handler = new DismissFailedNotificationCommandHandler(
            _failedNotificationQueriesMock.Object,
            _failedNotificationRepositoryMock.Object,
            _unitOfWorkMock.Object,
            TimeProvider.System);

        // Act
        var result = await handler.Handle(new DismissFailedNotificationCommand(id), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Notifications.CannotDismiss", result.Error.Code);

        _failedNotificationRepositoryMock.Verify(
            repository => repository.DismissAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Never());

        _unitOfWorkMock.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never());
    }
}