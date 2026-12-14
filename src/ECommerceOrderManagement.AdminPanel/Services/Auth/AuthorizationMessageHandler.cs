using System.Net;
using System.Net.Http.Headers;

namespace ECommerceOrderManagement.AdminPanel.Services.Auth;

public sealed class AuthorizationMessageHandler(AuthService authService) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var accessToken = await authService.GetValidAccessTokenAsync();

        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await authService.LogoutLocallyAsync();
        }

        return response;
    }
}