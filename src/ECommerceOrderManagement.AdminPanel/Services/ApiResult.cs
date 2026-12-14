using System.Net;

namespace ECommerceOrderManagement.AdminPanel.Services;

public class ApiResult
{
    protected ApiResult(bool isSuccess, string? errorMessage, HttpStatusCode? statusCode)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        StatusCode = statusCode;
    }

    public bool IsSuccess { get; }

    public string? ErrorMessage { get; }

    public HttpStatusCode? StatusCode { get; }

    public bool IsNotFound => StatusCode == HttpStatusCode.NotFound;

    public static ApiResult Success() => new(true, null, null);

    public static ApiResult Failure(string errorMessage, HttpStatusCode? statusCode = null) => new(false, errorMessage, statusCode);
}

public sealed class ApiResult<T> : ApiResult
{
    private ApiResult(bool isSuccess, T? data, string? errorMessage, HttpStatusCode? statusCode)
        : base(isSuccess, errorMessage, statusCode)
    {
        Data = data;
    }

    public T? Data { get; }

    public static ApiResult<T> Success(T data) => new(true, data, null, null);

    public static new ApiResult<T> Failure(string errorMessage, HttpStatusCode? statusCode = null) => new(false, default, errorMessage, statusCode);
}