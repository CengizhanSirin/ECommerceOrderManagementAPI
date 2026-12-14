using ECommerceOrderManagement.AdminPanel.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ECommerceOrderManagement.AdminPanel.Services;

public static class ApiErrorReader
{
    public static async Task<string> ReadMessageAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return "Oturumunuzun süresi doldu. Lütfen tekrar giriş yapın.";
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            return "Bu işlem için yetkiniz yok.";
        }

        if (response.StatusCode == HttpStatusCode.TooManyRequests)
        {
            var retryAfterSeconds = response.Headers.RetryAfter?.Delta?.TotalSeconds;

            return retryAfterSeconds is > 0
                ? $"Çok fazla deneme yaptınız. Lütfen {Math.Ceiling(retryAfterSeconds.Value)} saniye sonra tekrar deneyin."
                : "Çok fazla deneme yaptınız. Lütfen biraz bekleyip tekrar deneyin.";
        }

        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ApiProblem>();

            if (problem?.ValidationErrors is { Count: > 0 })
            {
                return string.Join(" ", problem.ValidationErrors.Select(error => error.ErrorMessage));
            }

            if (!string.IsNullOrWhiteSpace(problem?.Detail))
            {
                return problem.Detail;
            }

            if (!string.IsNullOrWhiteSpace(problem?.Title))
            {
                return problem.Title;
            }
        }
        catch (JsonException)
        {
        }

        return $"Beklenmeyen bir hata oluştu (HTTP {(int)response.StatusCode}).";
    }
}