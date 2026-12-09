using FluentValidation;

namespace ECommerceOrderManagement.Application.Features.Notifications.GetFailedNotifications;

public sealed class GetFailedNotificationsQueryValidator : AbstractValidator<GetFailedNotificationsQuery>
{
    public GetFailedNotificationsQueryValidator()
    {
        RuleFor(query => query.PageNumber)
           .GreaterThan(0)
           .WithErrorCode(NotificationValidationErrors.PageNumberMustBePositiveCode)
           .WithMessage(NotificationValidationErrors.PageNumberMustBePositiveMessage);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100)
            .WithErrorCode(NotificationValidationErrors.PageSizeOutOfRangeCode)
            .WithMessage(NotificationValidationErrors.PageSizeOutOfRangeMessage);

        RuleFor(query => query.Status)
            .Must(status => !status.HasValue || Enum.IsDefined(status.Value))
            .WithErrorCode(NotificationValidationErrors.StatusInvalidCode)
            .WithMessage(NotificationValidationErrors.StatusInvalidMessage);
    }
}