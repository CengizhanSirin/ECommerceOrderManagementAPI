using ECommerceOrderManagement.AdminPanel.Models;
using Microsoft.JSInterop;
using System.Text.Json;

namespace ECommerceOrderManagement.AdminPanel.Services.Auth;

public sealed class TokenStorage(IJSRuntime jsRuntime)
{
    private const string StorageKey = "ecommerce_admin_tokens";

    public async Task<AuthTokens?> GetAsync()
    {
        var json = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKey);

        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<AuthTokens>(json);
        }
        catch (JsonException)
        {
            // Bozuk bir kayıt varsa oturum yokmuş gibi davranıyoruz.
            return null;
        }
    }

    public async Task SaveAsync(AuthTokens tokens)
    {
        await jsRuntime.InvokeVoidAsync("localStorage.setItem", StorageKey, JsonSerializer.Serialize(tokens));
    }

    public async Task ClearAsync()
    {
        await jsRuntime.InvokeVoidAsync("localStorage.removeItem", StorageKey);
    }
}