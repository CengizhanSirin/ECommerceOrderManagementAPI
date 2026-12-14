using ECommerceOrderManagement.AdminPanel.Models;
using System.Net.Http.Json;
using System.Security.Claims;

namespace ECommerceOrderManagement.AdminPanel.Services.Auth;

public sealed class AuthService(
    IHttpClientFactory httpClientFactory,
    TokenStorage tokenStorage,
    AdminAuthenticationStateProvider authenticationStateProvider)
{
    public const string HttpClientName = "AuthApi";

    private const string AdminRole = "Admin";

    private static readonly TimeSpan RefreshThreshold = TimeSpan.FromSeconds(30);

    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    private HttpClient Http => httpClientFactory.CreateClient(HttpClientName);

    public async Task<ApiResult> LoginAsync(string email, string password)
    {
        HttpResponseMessage response;

        try
        {
            response = await Http.PostAsJsonAsync("api/auth/login", new LoginRequest(email, password));
        }
        catch (HttpRequestException)
        {
            return ApiResult.Failure("API'ye ulaşılamadı. API'nin çalıştığından emin olun.");
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            return ApiResult.Failure("E-posta veya şifre hatalı.");
        }

        if (!response.IsSuccessStatusCode)
        {
            return ApiResult.Failure(await ApiErrorReader.ReadMessageAsync(response));
        }

        var tokens = await response.Content.ReadFromJsonAsync<AuthTokens>();

        if (tokens is null)
        {
            return ApiResult.Failure("API'den token alınamadı.");
        }

        var isAdmin = JwtParser.ParseClaims(tokens.AccessToken)
            .Any(claim => claim.Type == ClaimTypes.Role && claim.Value == AdminRole);

        if (!isAdmin)
        {
            await TryRevokeRefreshTokenAsync(tokens.RefreshToken);

            return ApiResult.Failure("Bu panele sadece Admin rolündeki kullanıcılar giriş yapabilir.");
        }

        await tokenStorage.SaveAsync(tokens);

        authenticationStateProvider.NotifyStateChanged();

        return ApiResult.Success();
    }

    public async Task<string?> GetValidAccessTokenAsync()
    {
        var tokens = await tokenStorage.GetAsync();

        if (tokens is null)
        {
            return null;
        }

        if (!IsAccessTokenExpiring(tokens))
        {
            return tokens.AccessToken;
        }

        return await RefreshAsync();
    }

    public async Task LogoutAsync()
    {
        var tokens = await tokenStorage.GetAsync();

        if (tokens is not null)
        {
            await TryRevokeRefreshTokenAsync(tokens.RefreshToken);
        }

        await LogoutLocallyAsync();
    }

    public async Task LogoutLocallyAsync()
    {
        await tokenStorage.ClearAsync();

        authenticationStateProvider.NotifyStateChanged();
    }

    private async Task<string?> RefreshAsync()
    {
        await _refreshLock.WaitAsync();

        try
        {
            var tokens = await tokenStorage.GetAsync();

            if (tokens is null)
            {
                return null;
            }

            if (!IsAccessTokenExpiring(tokens))
            {
                return tokens.AccessToken;
            }

            HttpResponseMessage response;

            try
            {
                response = await Http.PostAsJsonAsync("api/auth/refresh", new RefreshRequest(tokens.RefreshToken));
            }
            catch (HttpRequestException)
            {
                return null;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                return tokens.AccessToken;
            }

            var newTokens = response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<AuthTokens>()
                : null;

            if (newTokens is null)
            {
                await LogoutLocallyAsync();
                return null;
            }

            await tokenStorage.SaveAsync(newTokens);

            return newTokens.AccessToken;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private async Task TryRevokeRefreshTokenAsync(string refreshToken)
    {
        try
        {
            await Http.PostAsJsonAsync("api/auth/logout", new LogoutRequest(refreshToken));
        }
        catch (HttpRequestException)
        {
        }
    }

    private static bool IsAccessTokenExpiring(AuthTokens tokens)
    {
        return tokens.AccessTokenExpiresAtUtc.ToUniversalTime() <= DateTime.UtcNow.Add(RefreshThreshold);
    }
}