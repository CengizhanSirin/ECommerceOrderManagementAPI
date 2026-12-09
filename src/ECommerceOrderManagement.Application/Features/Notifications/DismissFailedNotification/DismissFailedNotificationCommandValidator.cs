using FluentValidation;

namespace ECommerceOrderManagement.Application.Features.Notifications.DismissFailedNotification;

public sealed class DismissFailedNotificationCommandValidator : AbstractValidator<DismissFailedNotificationCommand>
{
    public DismissFailedNotificationCommandValidator()
    {
        RuleFor(command => command.NotificationId)
            .NotEmpty()
            .WithErrorCode(NotificationValidationErrors.NotificationIdRequiredCode)
            .WithMessage(NotificationValidationErrors.NotificationIdRequiredMessage);
    }
}