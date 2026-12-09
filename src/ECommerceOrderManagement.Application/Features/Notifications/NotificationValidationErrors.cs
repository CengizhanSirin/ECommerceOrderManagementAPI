namespace ECommerceOrderManagement.Application.Features.Notifications;

public static class NotificationValidationErrors
{
    public const string PageNumberMustBePositiveCode = "Notifications.PageNumberMustBePositive";
    public const string PageNumberMustBePositiveMessage = "Page number must be greater than zero.";

    public const string PageSizeOutOfRangeCode = "Notifications.PageSizeOutOfRange";
    public const string PageSizeOutOfRangeMessage = "Page size must be between 1 and 100.";

    public const string StatusInvalidCode = "Notifications.StatusInvalid";
    public const string StatusInvalidMessage = "Status is invalid.";

    public const string NotificationIdRequiredCode = "Notifications.NotificationIdRequired";
    public const string NotificationIdRequiredMessage = "Notification ID is required.";
}