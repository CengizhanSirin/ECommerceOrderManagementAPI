namespace ECommerceOrderManagement.AdminPanel.Models;

public sealed class ApiProblem
{
    public string? Title { get; init; }

    public string? Detail { get; init; }

    public int? Status { get; init; }

    public List<ApiValidationError>? ValidationErrors { get; init; }
}

public sealed record ApiValidationError(string PropertyName, string ErrorCode, string ErrorMessage);