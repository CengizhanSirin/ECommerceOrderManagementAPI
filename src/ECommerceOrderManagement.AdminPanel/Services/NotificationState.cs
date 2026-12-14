namespace ECommerceOrderManagement.AdminPanel.Services;

public sealed class NotificationState
{
    public event Action? Changed;

    public void NotifyChanged() => Changed?.Invoke();
}