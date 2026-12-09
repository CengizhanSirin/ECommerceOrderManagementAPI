using FluentValidation;

namespace ECommerceOrderManagement.Application.Features.Notifications.RetryFailedNotification;

public sealed class RetryFailedNotificationCommandValidator : AbstractValidator<RetryFailedNotificationCommand>
{
    public RetryFailedNotificationCommandValidator()
    {
        RuleFor(command => command.NotificationId)
            .NotEmpty()
            .WithErrorCode(NotificationValidationErrors.NotificationIdRequiredCode)
            .WithMessage(NotificationValidationErrors.NotificationIdRequiredMessage);
    }
}