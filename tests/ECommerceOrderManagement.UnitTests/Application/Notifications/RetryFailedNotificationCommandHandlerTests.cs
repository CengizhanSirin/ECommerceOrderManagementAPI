using ECommerceOrderManagement.Application.Common.Abstractions.Messaging;
using ECommerceOrderManagement.Application.Common.Abstractions.Notifications;
using ECommerceOrderManagement.Application.Common.Abstractions.Persistence;
using ECommerceOrderManagement.Application.Common.Exceptions;
using ECommerceOrderManagement.Application.Common.Results;
using ECommerceOrderManagement.Application.Features.Notifications;
using ECommerceOrderManagement.Application.Features.Notifications.RetryFailedNotification;
using Moq;

namespace ECommerceOrderManagement.UnitTests.Application.Notifications;

public sealed class RetryFailedNotificationCommandHandlerTests
{
    private const string Payload = "{\"paymentId\":\"p-1\"}";

    private readonly Mock<IFailedNotificationQueries> _failedNotificationQueriesMock = new();
    private readonly Mock<IFailedNotificationRepository> _failedNotificationRepositoryMock = new();
    private readonly Mock<IMessagePublisher> _messagePublisherMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    private RetryFailedNotificationCommandHandler CreateHandler()
    {
        return new RetryFailedNotificationCommandHandler(
            _failedNotificationQueriesMock.Object,
            _failedNotificationRepositoryMock.Object,
            _messagePublisherMock.Object,
            _unitOfWorkMock.Object,
            TimeProvider.System);
    }

    private Guid SetupNotification(FailedNotificationStatus status)
    {
        var id = Guid.NewGuid();

        _failedNotificationQueriesMock
            .Setup(queries => queries.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FailedNotificationReadModel(id, Payload, status));

        return id;
    }

    private void VerifyPublished(Times times)
    {
        _messagePublisherMock.Verify(publisher => publisher.PublishAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), times);
    }


    [Fact]
    public async Task Handle_ShouldPublishPayload_WhenNotificationIsFailed()
    {
        // Arrange
        var id = SetupNotification(FailedNotificationStatus.Failed);

        // Act
        var result = await CreateHandler().Handle(new RetryFailedNotificationCommand(id), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);

        _messagePublisherMock.Verify(publisher => publisher.PublishAsync(Payload, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task Handle_ShouldNotPublish_WhenNotificationIsNotFailed()
    {
        // Arrange
        var id = SetupNotification(FailedNotificationStatus.Resolved);

        // Act
        var result = await CreateHandler().Handle(new RetryFailedNotificationCommand(id), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Notifications.CannotRetry", result.Error.Code);

        VerifyPublished(Times.Never());
    }

    [Fact]
    public async Task Handle_ShouldNotPublish_WhenSaveHasConcurrencyConflict()
    {
        // Arrange
        var id = SetupNotification(FailedNotificationStatus.Failed);

        _unitOfWorkMock
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ConcurrencyConflictException());

        // Act
        var result = await CreateHandler().Handle(new RetryFailedNotificationCommand(id), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Notifications.ConcurrencyConflict", result.Error.Code);

        VerifyPublished(Times.Never());
    }

    [Fact]
    public async Task Handle_ShouldRegisterFailure_WhenPublishFails()
    {
        // Arrange
        var id = SetupNotification(FailedNotificationStatus.Failed);

        _messagePublisherMock
            .Setup(publisher => publisher.PublishAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Broker down"));

        // Act
        var result = await CreateHandler().Handle(new RetryFailedNotificationCommand(id), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.ServiceUnavailable, result.Error.Type);

        _failedNotificationRepositoryMock.Verify(
            repository => repository.RegisterRetryFailureAsync(id, It.Is<string>(error => error.Contains("Broker down")), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()),
            Times.Once());

        _unitOfWorkMock.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }
}