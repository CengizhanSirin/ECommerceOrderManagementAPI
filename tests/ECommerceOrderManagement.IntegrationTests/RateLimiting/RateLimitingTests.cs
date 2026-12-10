using ECommerceOrderManagement.API.Common.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using System.Net;
using System.Net.Http.Json;

namespace ECommerceOrderManagement.IntegrationTests.RateLimiting;

public sealed class RateLimitingTests
{
    private static async Task<WebApplication> CreateAppAsync()
    {
        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();

        builder.Services.AddRateLimitingExt();

        var app = builder.Build();

        app.UseRateLimiter();

        app.MapPost("/login", () => Results.Ok()).RequireRateLimiting(RateLimitingExtensions.LoginPolicy);
        app.MapPost("/refresh", () => Results.Ok()).RequireRateLimiting(RateLimitingExtensions.AuthPolicy);

        await app.StartAsync();

        return app;
    }

    [Fact]
    public async Task LoginPolicy_ShouldRejectSixthRequestWith429()
    {
        // Arrange
        await using var app = await CreateAppAsync();
        var client = app.GetTestClient();

        for (var attempt = 1; attempt <= 5; attempt++)
        {
            var allowedResponse = await client.PostAsync("/login", content: null);

            Assert.Equal(HttpStatusCode.OK, allowedResponse.StatusCode);
        }

        // Act
        var rejectedResponse = await client.PostAsync("/login", content: null);

        // Assert
        Assert.Equal(HttpStatusCode.TooManyRequests, rejectedResponse.StatusCode);
        Assert.True(rejectedResponse.Headers.Contains("Retry-After"));

        var problem = await rejectedResponse.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Equal("Auth.TooManyRequests", problem?.Title);
    }

    [Fact]
    public async Task Policies_ShouldUseSeparateCounters_WhenLoginLimitIsReached()
    {
        // Arrange
        await using var app = await CreateAppAsync();
        var client = app.GetTestClient();

        for (var attempt = 1; attempt <= 6; attempt++)
        {
            await client.PostAsync("/login", content: null);
        }

        // Act
        var refreshResponse = await client.PostAsync("/refresh", content: null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);
    }
}