namespace ECommerceOrderManagement.Infrastructure.Identity;

internal sealed class AdminUserOptions
{
    public const string SectionName = "AdminUser";

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FirstName { get; set; } = "System";

    public string LastName { get; set; } = "Admin";
}