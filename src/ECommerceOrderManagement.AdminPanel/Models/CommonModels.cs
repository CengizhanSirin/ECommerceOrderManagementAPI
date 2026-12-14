namespace ECommerceOrderManagement.AdminPanel.Models;

public sealed class PagedResult<TItem>
{
    public List<TItem> Items { get; init; } = [];

    public int PageNumber { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }

    public int TotalPages { get; init; }
}

public sealed class ApiProblem
{
    public string? Title { get; init; }

    public string? Detail { get; init; }

    public int? Status { get; init; }

    public List<ApiValidationError>? ValidationErrors { get; init; }
}

public sealed record ApiValidationError(string PropertyName, string ErrorCode, string ErrorMessage);

public sealed record CreatedResponse(Guid Id);