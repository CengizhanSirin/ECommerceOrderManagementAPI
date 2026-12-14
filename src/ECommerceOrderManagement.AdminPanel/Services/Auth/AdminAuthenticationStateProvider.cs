using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace ECommerceOrderManagement.AdminPanel.Services.Auth;

public sealed class AdminAuthenticationStateProvider(TokenStorage tokenStorage) : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var tokens = await tokenStorage.GetAsync();

        if (tokens is null || tokens.RefreshTokenExpiresAtUtc <= DateTime.UtcNow)
        {
            return Anonymous;
        }

        var claims = JwtParser.ParseClaims(tokens.AccessToken);

        var identity = new ClaimsIdentity(claims, authenticationType: "jwt", nameType: "email", roleType: ClaimTypes.Role);

        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public void NotifyStateChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}