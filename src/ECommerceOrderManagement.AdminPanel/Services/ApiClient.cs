using System.Net.Http.Json;

namespace ECommerceOrderManagement.AdminPanel.Services;

public sealed class ApiClient(IHttpClientFactory httpClientFactory)
{
    public const string HttpClientName = "Api";

    private const string ConnectionErrorMessage = "API'ye ulaşılamadı. API'nin çalıştığından emin olun.";

    private HttpClient Http => httpClientFactory.CreateClient(HttpClientName);

    public async Task<ApiResult<T>> GetAsync<T>(string url)
    {
        try
        {
            var response = await Http.GetAsync(url);

            return await ToResultAsync<T>(response);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Failure(ConnectionErrorMessage);
        }
    }

    public async Task<ApiResult<TResponse>> PostAsync<TResponse>(string url, object body)
    {
        try
        {
            var response = await Http.PostAsJsonAsync(url, body);

            return await ToResultAsync<TResponse>(response);
        }
        catch (HttpRequestException)
        {
            return ApiResult<TResponse>.Failure(ConnectionErrorMessage);
        }
    }

    public async Task<ApiResult> PostAsync(string url, object? body = null)
    {
        try
        {
            var response = body is null
                ? await Http.PostAsync(url, content: null)
                : await Http.PostAsJsonAsync(url, body);

            return await ToResultAsync(response);
        }
        catch (HttpRequestException)
        {
            return ApiResult.Failure(ConnectionErrorMessage);
        }
    }

    public async Task<ApiResult> PutAsync(string url, object body)
    {
        try
        {
            var response = await Http.PutAsJsonAsync(url, body);

            return await ToResultAsync(response);
        }
        catch (HttpRequestException)
        {
            return ApiResult.Failure(ConnectionErrorMessage);
        }
    }

    public async Task<ApiResult> DeleteAsync(string url)
    {
        try
        {
            var response = await Http.DeleteAsync(url);

            return await ToResultAsync(response);
        }
        catch (HttpRequestException)
        {
            return ApiResult.Failure(ConnectionErrorMessage);
        }
    }

    private static async Task<ApiResult<T>> ToResultAsync<T>(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<T>.Failure(await ApiErrorReader.ReadMessageAsync(response), response.StatusCode);
        }

        var data = await response.Content.ReadFromJsonAsync<T>();

        return data is null
            ? ApiResult<T>.Failure("API boş bir yanıt döndürdü.")
            : ApiResult<T>.Success(data);
    }

    private static async Task<ApiResult> ToResultAsync(HttpResponseMessage response)
    {
        return response.IsSuccessStatusCode
            ? ApiResult.Success()
            : ApiResult.Failure(await ApiErrorReader.ReadMessageAsync(response), response.StatusCode);
    }
}